using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupRefinerSkillController : UIControllerBase
{
	private UISceneLayer m_rootLayer;

	public CommonUIStateController m_stateCtrl;

	public Transform m_skillIconDummy;

	public Image m_skillIconImg;

	public Text m_skillFireNumText;

	public Transform m_skillPassiveTag;

	public Transform m_skillFireTag;

	public UnderscoreLinkText m_skillDesc;

	public Image m_refinerHead;

	public void Init(Transform p1, UnderscoreLinkText p2, Image p3)
	{
		m_skillIconDummy = p1;
		m_skillDesc = p2;
		m_refinerHead = p3;
		if (null != m_skillDesc)
		{
			m_skillDesc.OnLinkClick.AddListener(OnContentLinkTextClick);
			m_skillDesc.NeedPassClickEvent = true;
		}
	}

	public void UpdateView(int p1)
	{
		UpdateSkillView(p1);
	}

	public void SetGreyState(bool p1)
	{
		if (null != m_stateCtrl)
		{
			m_stateCtrl.SetToUIStateExtra(p1 ? "Grey" : "Common");
		}
	}

	private void UpdateSkillView(int p1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return;
		}
		int p2 = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
		if (null != m_skillIconDummy)
		{
			if (m_skillIconDummy.childCount < 1)
			{
				GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodGroupingRefinerSkillItemPrefab.prefab"), m_skillIconDummy);
				m_skillIconImg = gameObject.transform.Find("SkillIconImage").GetComponent<Image>();
				m_skillPassiveTag = gameObject.transform.Find("PassiveTag");
				m_skillFireTag = gameObject.transform.Find("FireGroup");
				m_skillFireNumText = gameObject.transform.Find("FireGroup/Text").GetComponent<Text>();
				m_stateCtrl = gameObject.GetComponent<CommonUIStateController>();
			}
			bool flag = SouShenUIUtility.IsRefinerHasSpellEffect(p1);
			m_skillFireTag.SetActiveSafely(flag);
			m_skillPassiveTag.SetActiveSafely(!flag);
			m_skillFireNumText.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
			m_skillIconImg.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
		}
		if (null != m_skillDesc)
		{
			m_skillDesc.SetContentText(configDataSouShenMonsterRefinerInfo.SpellEffectDesc);
		}
		if (null != m_refinerHead)
		{
			m_refinerHead.sprite = UIUtility.GetHeadIconWithSkin(p2, p2: false);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (null == m_rootLayer)
		{
			m_rootLayer = m_skillDesc.GetComponentInParent<UISceneLayer>();
		}
		RectTransform component = m_skillDesc.GetComponent<RectTransform>();
		Vector3 vector = m_rootLayer.transform.worldToLocalMatrix.MultiplyPoint3x4(component.position);
		_ = m_rootLayer.transform.GetComponent<RectTransform>().rect.width;
		Vector2 p3 = ((vector.x < 0f) ? new Vector2(vector.x + 450f, 0f) : new Vector2(vector.x - 450f, 0f));
		if (p1.Equals("skill"))
		{
			CommonSkillSimpleDescUIController.ShowSkillDesc(p2, m_rootLayer.transform, p3);
		}
		else if (p1.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(p2, m_rootLayer.transform, p3);
		}
	}
}
