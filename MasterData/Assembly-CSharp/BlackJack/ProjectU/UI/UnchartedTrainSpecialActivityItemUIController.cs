using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedTrainSpecialActivityItemUIController : UnchartedTrainItemUIController
{
	[AutoBind("./New", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_newChapterTag;

	public UnchartedSpecialActivityButtonConfig UnchartedBtnConfig { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		UnchartedBtnConfig = GetComponent<UnchartedSpecialActivityButtonConfig>();
	}

	public override void UpdateView(ConfigDataSecretsInfo _1)
	{
		m_info = _1;
		m_isUnlocked = false;
		if (UnchartedBtnConfig != null)
		{
			m_isUnlocked = GameStaticVar.gamePlayer._0024lpD(UnchartedBtnConfig.gameFuncType, out m_errorCode);
		}
		m_newChapterTag.SetActiveSafely(SouShenUIUtility.ShowNewChapterTag());
		m_highLightStateCtrl.SetToUIStateExtra("Hide");
		m_greyStateCtrl.SetToUIStateExtra(m_isUnlocked ? "Normal" : "Grey", true);
	}

	public override bool CheckActive()
	{
		if (UnchartedBtnConfig != null)
		{
			return UnchartedBtnConfig.CheckActive();
		}
		return false;
	}

	public override void UpdateRedMark()
	{
		bool flag = false;
		if (m_info != null)
		{
			if (m_info.CopyType == SecretsCopyType.SecretsCopyType_SouShen)
			{
				flag = SouShenEntryUITask.HasRootRedPoint();
			}
			else
			{
				flag = ((m_info.CopyType != SecretsCopyType.SecretsCopyType_GDTribulation) ? UnchartedUIUtility.NeedShowRedMarkOnSpecialTopType(m_info.ID) : GDTribulationMainUtil.UpdateRedPoint(m_info.Params.GetValueSafely(0, 0)));
			}
		}
		m_redMark.SetActiveSafely(flag);
	}
}
