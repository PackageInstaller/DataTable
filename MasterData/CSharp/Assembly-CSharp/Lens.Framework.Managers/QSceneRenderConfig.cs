using System;
using System.Collections.Generic;

namespace Lens.Framework.Managers;

[Serializable]
public class QSceneRenderConfig
{
	public string SceneName;

	public bool IsGlobalConfig;

	public bool EnableRetileParams;

	public bool EnablePrefabRetileParams;

	public List<QRetileParam> RetileParams = new List<QRetileParam>();

	public List<QRetileParam> FixedRetileParams = new List<QRetileParam>();

	public List<QRetileParam> PrefabRetileParams = new List<QRetileParam>();

	public bool EnableHLodParams;

	public List<QHLODParam> HLODParams = new List<QHLODParam>();
}
