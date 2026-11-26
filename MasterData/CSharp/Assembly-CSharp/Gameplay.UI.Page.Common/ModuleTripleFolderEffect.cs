using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Gameplay.UI.Page.Common;

public class ModuleTripleFolderEffect : UILuaModule
{
	protected const string IMG1 = "img1";

	protected const string IMG2 = "img2";

	protected const string IMG3 = "img3";

	protected const string IMG4 = "img4";

	protected const string IMG5 = "img5";

	protected const string IMG6 = "img6";

	protected LRawImageBinderWrap<string> m_img1;

	protected LRawImageBinderWrap<string> m_img2;

	protected LRawImageBinderWrap<string> m_img3;

	protected LRawImageBinderWrap<string> m_img4;

	protected LRawImageBinderWrap<string> m_img5;

	protected LRawImageBinderWrap<string> m_img6;

	protected const string ANIM_PAGE = "animPage";

	protected Animation m_animPage;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animPage = bind.GetComponent<Animation>("animPage");
		m_img1 = new LRawImageBinderWrap<string>("img1", bind);
		m_img2 = new LRawImageBinderWrap<string>("img2", bind);
		m_img3 = new LRawImageBinderWrap<string>("img3", bind);
		m_img4 = new LRawImageBinderWrap<string>("img4", bind);
		m_img5 = new LRawImageBinderWrap<string>("img5", bind);
		m_img6 = new LRawImageBinderWrap<string>("img6", bind);
	}

	public override void SetUiName()
	{
		uiName = "moduleTripleFolderEffect";
	}

	public void SetSoulessenceId(int itemId)
	{
		scriptObject.DoAction("receiveRewards", itemId);
	}

	public void Pause()
	{
		scriptObject.DoAction("PauseAnim");
	}

	public void Resume()
	{
		scriptObject.DoAction("ResumeAnim");
	}
}
