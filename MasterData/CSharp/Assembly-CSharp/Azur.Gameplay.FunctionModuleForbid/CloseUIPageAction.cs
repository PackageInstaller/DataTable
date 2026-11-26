using Azur.Gameplay.UI;

namespace Azur.Gameplay.FunctionModuleForbid;

public class CloseUIPageAction : ForbidAction
{
	private string m_PageName;

	public override bool allowMultiple => false;

	public override uint objIndex { get; set; }

	public override int version { get; set; }

	internal void Init(string pageName)
	{
		m_PageName = pageName;
	}

	internal override void OnForbid()
	{
		if (!string.IsNullOrEmpty(m_PageName))
		{
			EUIStatus pageStatus = UIManager.GetPageStatus(m_PageName);
			if (pageStatus != EUIStatus.None && pageStatus != EUIStatus.Closed && pageStatus != EUIStatus.ReqClose)
			{
				UIManager.Close(m_PageName);
			}
		}
	}

	public override void OnReset()
	{
		m_PageName = null;
	}
}
