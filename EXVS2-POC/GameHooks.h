#pragma once
#include "Version.h"
#include <Windows.h>

void InitializeHooks(GameVersion game_version);
void InitializeHooks(GameVersion game_version, HMODULE target_module);