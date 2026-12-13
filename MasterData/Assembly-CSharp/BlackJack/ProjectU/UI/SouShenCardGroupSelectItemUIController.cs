using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupSelectItemUIController : ScrollItemBaseUIController
{
	public Action<UIControllerBase> EventOnUIItemEditClick;

	private SouShenCardGroupRefinerSkillController m_refineSkillCtrl;

	private SouShenCardGroupCostPreviewController m_previewCtrl;

	[AutoBind("./CharactGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refinerCtrl;

	[AutoBind("./EditButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editBtn;

	[AutoBind("./CharactGroup/DetailGroup/SkillDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillIconDummy;

	[AutoBind("./CharactGroup/DetailGroup/DetailScorllView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillIconDesc;

	[AutoBind("./CharactGroup/HeadGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_refinerHeadImg;

	[AutoBind("./CharactGroup/DetailGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_nameTxt;

	[AutoBind("./CharactGroup/DetailGroup/ValueGroup/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./NumericalPreviewGroup/Symbol/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cardPreviewParent;

	[AutoBind("./NumericalPreviewGroup/Power/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_costPreviewParent;

	public int GroupId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_editBtn.OnClick.AddListener(OnEditBtnClick);
		m_refineSkillCtrl = gameObject.AddComponent<SouShenCardGroupRefinerSkillController>();
		m_refineSkillCtrl.Init(m_skillIconDummy, m_skillIconDesc, m_refinerHeadImg);
		m_previewCtrl = gameObject.AddComponent<SouShenCardGroupCostPreviewController>();
		m_previewCtrl.Init(m_cardPreviewParent, m_costPreviewParent);
		m_nameTxt.onEndEdit.AddListener(OnChangeGroupName);
		m_nameTxt.interactable = false;
	}

	public void UpdateView(SouShenCardGroupInfo _1)
	{
		GroupId = _1.GroupId;
		m_nameTxt.text = SouShenCardGroupEditUtil.GetGroupName(_1);
		int groupCardCount = SouShenCardGroupEditUtil.GetGroupCardCount(_1);
		string text = "<color=#FF1818FF>{0}/{1}</color>";
		string text2 = "<color=#6B4129FF>{0}/{1}</color>";
		string format = ((groupCardCount >= ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum) ? text2 : text);
		m_numTxt.text = string.Format(format, groupCardCount, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
		m_refinerCtrl.SetToUIStateExtra((_1.MonsterRefinerId > 0) ? "Normal" : "Empty");
		if (_1.MonsterRefinerId > 0)
		{
			m_refineSkillCtrl.UpdateView(_1.MonsterRefinerId);
		}
		m_previewCtrl.UpdateView(_1);
	}

	private void OnEditBtnClick()
	{
		if (EventOnUIItemEditClick != null)
		{
			EventOnUIItemEditClick(this);
		}
	}

	private void OnChangeGroupName(string _1)
	{
		SouShenCardGroupEditUtil.SendRenameReq(GroupId, _1, delegate
		{
			SouShenCardGroupInfo souShenCardGroupInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024aEe(GroupId) : null);
			m_nameTxt.text = SouShenCardGroupEditUtil.GetGroupName(souShenCardGroupInfo);
		});
	}
}
