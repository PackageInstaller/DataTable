using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultiMainPage : UIModule
{
	private LButton m_BtnClick;

	private GameObject m_GoSelf;

	public override void Created()
	{
		InitStaticUI();
	}

	public override void OnPreOpen()
	{
		m_BtnClick?.onClick.AddListener(OnBtnClick);
	}

	public override void OnClose()
	{
		m_BtnClick?.onClick.RemoveAllListeners();
	}

	public override void Destroy()
	{
		base.Destroy();
		ClearStaticUI();
	}

	private void InitStaticUI()
	{
		m_BtnClick = bind.GetComponent<LButton>("click_button");
		m_GoSelf = bind.GetComponent<RectTransform>("ModuleMultiMainPage")?.gameObject;
		if (m_BtnClick == null)
		{
			MJLog.LogError("Multi Team Get LButton failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoSelf == null)
		{
			MJLog.LogError("Multi Team Get RectTransform failed, gameobject name: {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_BtnClick = null;
	}

	private void OnBtnClick()
	{
		UIManager.Close<PageMultiTeam>();
	}

	private void SetModuleVisible(bool visible)
	{
		m_GoSelf?.SetActive(visible);
	}
}
