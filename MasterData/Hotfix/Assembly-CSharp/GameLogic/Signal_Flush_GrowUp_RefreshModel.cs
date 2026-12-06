using GameLogic.Data;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_GrowUp_RefreshModel(GameData_Model modelData, GameData_Item itemData, GameData_Equip equipData, AnimDir dir, bool own, bool unlock);
