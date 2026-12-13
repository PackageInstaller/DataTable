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

	public void Init(Transform _1, UnderscoreLinkText _1, Image _1)
	{
		m_skillIconDummy = _1;
		m_skillDesc = _1;
		m_refinerHead = _1;
		if (null != m_skillDesc)
		{
			m_skillDesc.OnLinkClick.AddListener(OnContentLinkTextClick);
			m_skillDesc.NeedPassClickEvent = true;
		}
	}

	public void UpdateView(int _1)
	{
		UpdateSkillView(_1);
	}

	public void SetGreyState(bool _1)
	{
		if (null != m_stateCtrl)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Grey" : "Common");
		}
	}

	private void UpdateSkillView(int _1)
	{
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1);
		if (configDataSouShenMonsterRefinerInfo == null)
		{
			return;
		}
		int num = ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId);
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
			bool flag = SouShenUIUtility.IsRefinerHasSpellEffect(_1);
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
			m_refinerHead.sprite = UIUtility.GetHeadIconWithSkin(num, _1: false);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (null == m_rootLayer)
		{
			m_rootLayer = m_skillDesc.GetComponentInParent<UISceneLayer>();
		}
		RectTransform component = m_skillDesc.GetComponent<RectTransform>();
		Vector3 vector = m_rootLayer.transform.worldToLocalMatrix.MultiplyPoint3x4(component.position);
		_ = m_rootLayer.transform.GetComponent<RectTransform>().rect.width;
		Vector2 vector2 = ((vector.x < 0f) ? new Vector2(vector.x + 450f, 0f) : new Vector2(vector.x - 450f, 0f));
		if (_1.Equals("skill"))
		{
			CommonSkillSimpleDescUIController.ShowSkillDesc(_1, m_rootLayer.transform, vector2);
		}
		else if (_1.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, m_rootLayer.transform, vector2);
		}
	}
}
