using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Managers;

[Serializable]
public class QPlatformSceneRenderConfig
{
	[Header("全局配置")]
	public QSceneRenderConfig GlobalConfig;

	[Header("场景配置")]
	public List<QSceneRenderConfig> SceneOverrides = new List<QSceneRenderConfig>();

	public QPlatformSceneRenderConfig()
	{
		GlobalConfig = new QSceneRenderConfig();
		GlobalConfig.IsGlobalConfig = true;
		GlobalConfig.EnableRetileParams = true;
		GlobalConfig.EnableHLodParams = true;
	}
}
