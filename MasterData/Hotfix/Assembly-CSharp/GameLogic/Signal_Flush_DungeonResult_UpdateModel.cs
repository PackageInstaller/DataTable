using GameLogic.Data;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DungeonResult_UpdateModel(UI_DungeonResult.PageLabel labelType, int modelId, GameData_CharacterAwaken awakeData);
