using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditRightRefinerUIController : ScrollItemBaseUIController
{
	private SouShenCardGroupRefinerSkillController m_refineSkillCtrl;

	[AutoBind("./MaterialState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_groupStateCtrl;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameTxt;

	[AutoBind("./NexText", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_newTag;

	[AutoBind("./SkillGroup/SkillDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillIconDummy;

	[AutoBind("./DetailScorllView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillIconDesc;

	[AutoBind("./HeadGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headImg;

	[AutoBind("./HeadGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charNameTxt;

	[AutoBind("./SelectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_selectTrans;

	public int RefinerCnfId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_refineSkillCtrl = gameObject.AddComponent<SouShenCardGroupRefinerSkillController>();
		m_refineSkillCtrl.Init(m_skillIconDummy, m_skillIconDesc, m_headImg);
	}

	public void UpdateView(int _1, int _1)
	{
		RefinerCnfId = SouShenCardGroupEditUtil.GetRefinerCnfIdByCardId(_1);
		bool flag = SouShenCardGroupEditUtil.HaveCard(_1, ENSouShenCardGroupCardType.Refiner);
		bool flag2 = SouShenCardGroupEditUtil.IsCardInGroup(RefinerCnfId, _1, ENSouShenCardGroupCardType.Refiner);
		m_refineSkillCtrl.UpdateView(RefinerCnfId);
		m_groupStateCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray");
		m_selectTrans.SetActiveSafely(flag2);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(RefinerCnfId);
		m_charNameTxt.text = configDataCharacterInfo.Name;
		m_skillNameTxt.text = configDataSouShenMonsterRefinerInfo.SpellEffectName;
		m_newTag.SetActiveSafely(flag && SouShenCardGroupEditUtil.HaveRedPoint(ENSouShenCardGroupCardType.Refiner, _1));
		if (flag)
		{
			SouShenCardGroupEditUtil.RemoveRedPoint(ENSouShenCardGroupCardType.Refiner, _1);
		}
	}
}
