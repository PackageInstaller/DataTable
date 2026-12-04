using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class UICreateConfig : IUICreateConfig, IBaseUIConfig
{
	public string prefabName { get; set; }

	public string parentPath { get; set; } = string.Empty;

	public EUILayer layer { get; set; }

	public bool permanent { get; set; }

	public bool isFullScreen { get; set; }

	public UIBlurType blurType { get; set; }

	public int blurDownSampling { get; set; } = 2;

	public string prefabPath { get; private set; }

	public bool allowMultiple { get; set; }

	public int businessType { get; set; }

	public IUICreateConfig Init()
	{
		if (string.IsNullOrEmpty(prefabPath))
		{
			string text = prefabName;
			if (!string.IsNullOrEmpty(parentPath))
			{
				text = parentPath + "/" + text;
			}
			prefabPath = FrameworkPath.GetUIPrefabPath(text);
		}
		if (permanent && allowMultiple)
		{
			allowMultiple = false;
			LogGame.LogError("UI配置错误：常驻UI不允许多开。" + prefabName);
		}
		return this;
	}
}
