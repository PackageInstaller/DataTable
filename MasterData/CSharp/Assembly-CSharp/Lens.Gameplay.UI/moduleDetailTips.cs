using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleDetailTips : UIModule
{
	protected const string TXT_TITTLE = "txt_tittle";

	protected const string TXT_DESC = "txt_desc";

	protected const string ACTIVE_ROOT = "active_root";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTittle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_activeRoot;

	protected const string ANIM = "Anim";

	protected Animation m_anim;

	private TimerComponent m_timer;

	private const string CLOSE_TIMER = "close";

	private const float CLOSE_ANIM_DURATION = 0.167f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animation>("Anim");
		m_txtTittle = new LTextMeshProUGUIBinderWrap<string>("txt_tittle", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public void InitModule(int introId)
	{
		TDCommonAnnotation data = TDBaseTable<TDCommonAnnotationTable, TDCommonAnnotation, int>.GetData(introId);
		if (data != null)
		{
			m_txtTittle.Value = data.name.value;
			m_txtDesc.Value = data.desc.value;
		}
		else
		{
			m_txtTittle.Value = "";
			m_txtDesc.Value = "";
		}
	}

	public void EnableShow(bool bShow)
	{
		if (bShow)
		{
			if (m_timer.FindTimer("close"))
			{
				m_timer.RemoveTimer("close");
			}
			m_activeRoot.Value = true;
			PlayOpenAnim();
			return;
		}
		PlayCloseAnim();
		if (m_timer.FindTimer("close"))
		{
			m_timer.RemoveTimer("close");
		}
		m_timer.AddTimerOnce("close", (float _) =>
		{
			m_activeRoot.Value = false;
		}, 0.167f);
	}

	public void PlayOpenAnim()
	{
		m_anim.Play("anim_NameIntroduce_arrow_in");
	}

	public void PlayCloseAnim()
	{
		m_anim.Play("anim_NameIntroduce_arrow_out");
	}
}
