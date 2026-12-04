using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public interface ICompositeEditTool
{
	ISingleSceneExportConfig GetSingleExportConfig(string _eventName, Transform _parentTrans);

	EModuleCfgType GetModuleType();
}
