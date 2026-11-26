using Cysharp.Text;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleTravelCheckResult_Qiandai : ModuleTravelCheckResult
{
	protected const string IMG_VALUE_2 = "img_value_2";

	protected const string GO_FIRST_TIP = "go_firstTip";

	protected const string GO_SECOND_TIP = "go_secondTip";

	protected LImageBinderWrap<string> m_imgValue2;

	protected GameObjectBinderWrapBool m_goFirstTip;

	protected GameObjectBinderWrapBool m_goSecondTip;

	protected const string ANIMATOR_1 = "animator_1";

	protected const string ANIMATOR_2 = "animator_2";

	protected const string RESULT_CTRL = "result_ctrl";

	protected Animator m_animator1;

	protected Animator m_animator2;

	protected LUIStateController m_resultCtrl;

	private string pathDiceImg => "UI/Page/Scenario_Cul104001/tex_cul104001_travel_icon_dice_0{0}.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator1 = bind.GetComponent<Animator>("animator_1");
		m_animator2 = bind.GetComponent<Animator>("animator_2");
		m_resultCtrl = bind.GetComponent<LUIStateController>("result_ctrl");
		m_imgValue2 = new LImageBinderWrap<string>("img_value_2", bind);
		m_goFirstTip = new GameObjectBinderWrapBool("go_firstTip", bind);
		m_goSecondTip = new GameObjectBinderWrapBool("go_secondTip", bind);
	}

	protected override void SetDiceImg(int roll)
	{
		int minInclusive = Mathf.Max(1, roll - 6);
		int num = Mathf.Min(6, roll - 1);
		int num2 = Random.Range(minInclusive, num + 1);
		int num3 = roll - num2;
		m_imgValue.Value = string.Format(pathDiceImg, num2.ToString());
		m_imgValue2.Value = string.Format(pathDiceImg, num3.ToString());
		m_animator1.SetTrigger("result");
		m_animator2.SetTrigger("result");
	}

	protected override void UpdateDifficultyTip(int roll = -1)
	{
		if (roll == -1)
		{
			m_goFirstTip.Value = true;
			m_goSecondTip.Value = false;
			m_txtValue.Value = cachePoint.ToString();
			return;
		}
		m_goFirstTip.Value = false;
		m_goSecondTip.Value = true;
		string arg;
		if (roll > cachePoint)
		{
			arg = ">";
		}
		else
		{
			arg = ((roll < cachePoint) ? "<" : "=");
		}
		m_txtValue.Value = ZString.Format("{0}{1}{2}", roll, arg, cachePoint);
	}

	protected override void SetResultImg(bool success)
	{
		m_resultCtrl.SetToUIState(success ? "success" : "fail");
	}

	public override void FadeIn()
	{
		base.FadeIn();
		m_animator1.keepAnimatorStateOnDisable = true;
		m_animator2.keepAnimatorStateOnDisable = true;
	}

	public override void FadeOut()
	{
		base.FadeOut();
		m_animator1.SetTrigger("out");
		m_animator2.SetTrigger("out");
		m_animator1.keepAnimatorStateOnDisable = false;
		m_animator2.keepAnimatorStateOnDisable = false;
	}
}
