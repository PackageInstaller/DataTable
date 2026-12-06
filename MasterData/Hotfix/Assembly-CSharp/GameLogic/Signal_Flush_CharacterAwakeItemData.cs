using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_CharacterAwakeItemData(GameData_CharacterAwaken characterAwaken, GameData_Item dataItem, int nowCount, int holdCount, bool isLock, bool isNowAwake);
