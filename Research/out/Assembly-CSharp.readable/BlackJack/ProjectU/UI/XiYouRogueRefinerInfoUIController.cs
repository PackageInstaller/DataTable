using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueRefinerInfoUIController : UIControllerBase
{
	private SouShenCardGroupInfo m_groupInfo;

	private XiYouRogueRefinerInfoCommonController m_refinerCommonCtrl;

	private List<GameObject> m_tagList = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_rootTrans;

	[AutoBind("./Root/BackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/UponGroup/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Root/UponGroup/HeroImage/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillDummy;

	[AutoBind("./Root/UponGroup/RightGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Root/UponGroup/RightGroup/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesc;

	[AutoBind("./Root/UponGroup/RightGroup/AttributesGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_tagAttri;

	[AutoBind("./Root/UponGroup/BottomGroup/CategoryGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_buffAttr1;

	[AutoBind("./Root/UponGroup/BottomGroup/ContinuedGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_buffAttr2;

	[AutoBind("./Root/UponGroup/BottomGroup/RangeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_buffAttr3;

	[AutoBind("./Root/UponGroup/BottomGroup/ScopeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_buffAttr4;

	[AutoBind("./Root/UponGroup/BottomGroup/CategoryGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buffAttr1Text;

	[AutoBind("./Root/UponGroup/BottomGroup/ContinuedGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buffAttr2Text;

	[AutoBind("./Root/UponGroup/BottomGroup/RangeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffAttr3Text;

	[AutoBind("./Root/UponGroup/BottomGroup/ScopeGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffAttr4Text;

	[AutoBind("./Root/UnderGroup/CardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_cardScroll;

	[AutoBind("./Root/UnderGroup/CardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_cardPool;

	[AutoBind("./Root/UnderGroup/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefab;

	[AutoBind("./Root/UponGroup/RightGroup/AttributesGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tagRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_refinerCommonCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRogueRefinerInfoCommonController>(gameObject);
		m_refinerCommonCtrl.InitRefinerTransforms(m_skillDummy, m_skillDesc, m_heroImg, null, null, m_cardScroll, p7: true);
		m_refinerCommonCtrl.EventOnCardClick = m_refinerCommonCtrl.OnCardDetailButtonClick;
		m_tagList.Clear();
		foreach (GameObject child in m_tagRoot.GetChildren())
		{
			m_tagList.Add(child);
			child.SetActiveSafely(p2: false);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, int p2, Vector3 p3)
	{
		if (p1)
		{
			m_groupInfo = SouShenCardGroupInfo._0024Lmb(p2);
			UISceneLayer componentInParent = m_rootTrans.GetComponentInParent<UISceneLayer>();
			Vector3 vector = componentInParent.transform.InverseTransformPoint(p3);
			float num = componentInParent.GetComponent<RectTransform>().rect.width / 2f - (1f - m_rootTrans.pivot.x) * m_rootTrans.rect.width;
			float num2 = vector.x + m_rootTrans.pivot.x * m_rootTrans.rect.width + 200f;
			float num3 = vector.x - (1f - m_rootTrans.pivot.x) * m_rootTrans.rect.width - 200f;
			float x = ((num2 > num) ? num3 : num2);
			m_rootTrans.anchoredPosition = new Vector2(x, 0f);
		}
		m_refinerCommonCtrl.UpdatePanelInfo(p1, m_groupInfo);
		SouShenUIUtility.ShowRefinerSkillDescByInfoTool(m_groupInfo.MonsterRefinerId, m_buffAttr2Text, m_buffAttr1Text, m_buffAttr4Text, m_buffAttr3Text, m_buffAttr2.gameObject, m_buffAttr1.gameObject, m_buffAttr4.gameObject, m_buffAttr3.gameObject);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ((m_groupInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(m_groupInfo._0024Wmb()));
		m_nameTxt.text = ((configDataSouShenMonsterRefinerInfo != null) ? configDataSouShenMonsterRefinerInfo.Name : "?");
		ConfigDataSouShenTagDesc configDataSouShenTagDesc = ConfigDataLoader.Instance.GetConfigDataSouShenTagDesc((int)(configDataSouShenMonsterRefinerInfo?.InitTag ?? SouShenTag.SouShenTag_None));
		if (configDataSouShenTagDesc != null && m_tagList.Count > 0)
		{
			m_tagList.get_Item(0).GetComponentInChildren<Text>().SetTextSafely(configDataSouShenTagDesc.Desc);
		}
	}
}
