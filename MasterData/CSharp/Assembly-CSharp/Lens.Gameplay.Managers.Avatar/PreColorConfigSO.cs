using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[CreateAssetMenu(fileName = "ast_preColorConfig", menuName = "CreateCustomAsset/角色/创建角色颜色预设配置")]
public class PreColorConfigSO : ScriptableObject
{
	[Serializable]
	public class PreColorTemplate
	{
		public string colorType;

		[NonReorderable]
		public List<Param> paramList = new List<Param>();
	}

	[Serializable]
	public class Param
	{
		public string matType;

		public string key;

		public ParamType type;
	}

	public enum ParamType
	{
		Color,
		Float,
		KeyWord
	}

	[NonReorderable]
	public List<PreColorTemplate> preColorDatas = new List<PreColorTemplate>();
}
