using System.Collections.Generic;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic;

public delegate void Signal_Flush_Talent_RefreshTalentTreeData(Dictionary<int, List<TalentNode>> treeData1, Dictionary<int, List<TalentNode>> treeData2, Dictionary<int, List<TalentNode>> treeData3);
