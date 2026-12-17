#define WIN32_LEAN_AND_MEAN
#include <windows.h>

// VLC 3.0 x64 module descriptor ABI (include/vlc_plugin.h).
// The launcher needs no VLC object fields or libvlccore imports.
typedef int (*SetProperty)(void *, void *, int, ...);
enum { CREATE_MODULE=0, CAPABILITY=0x102, SCORE=0x103, OPEN_CB=0x104,
       CLOSE_CB=0x105, MODULE_NAME_ID=0x107, DESCRIPTION=0x109 };

extern IMAGE_DOS_HEADER __ImageBase;

static int Open(void *unused) {
    (void)unused;
    WCHAR path[MAX_PATH];
    DWORD n = GetModuleFileNameW((HMODULE)&__ImageBase, path, MAX_PATH);
    if (!n || n >= MAX_PATH) return -1;
    while (n && path[n-1] != L'\\') --n;
    const WCHAR exe[] = L"SeekPreview.exe";
    if (!n || n + ARRAYSIZE(exe) > MAX_PATH) return -1;
    for (unsigned i=0; i<ARRAYSIZE(exe); ++i) path[n+i] = exe[i];

    STARTUPINFOW si = {0};
    PROCESS_INFORMATION pi = {0};
    si.cb = sizeof(si);
    // Launch only the fixed sibling GUI application. No shell or media arguments.
    if (!CreateProcessW(path, NULL, NULL, NULL, FALSE, CREATE_NO_WINDOW,
                        NULL, NULL, &si, &pi)) return -1;
    CloseHandle(pi.hThread);
    CloseHandle(pi.hProcess);
    return 0;
}

static void Close(void *unused) { (void)unused; }

__declspec(dllexport) int vlc_entry__3_0_0f(SetProperty set, void *ctx) {
    void *m = NULL;
    if (set(ctx, NULL, CREATE_MODULE, &m) ||
        set(ctx, m, MODULE_NAME_ID, "seekpreview") ||
        set(ctx, m, DESCRIPTION, "Seek Preview launcher") ||
        set(ctx, m, CAPABILITY, "services_discovery") ||
        set(ctx, m, SCORE, 0) ||
        set(ctx, m, OPEN_CB, "Open", (void *)Open) ||
        set(ctx, m, CLOSE_CB, "Close", (void *)Close)) return -1;
    return 0;
}
