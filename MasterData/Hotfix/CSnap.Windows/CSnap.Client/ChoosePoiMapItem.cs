using CSnap.Gameplay;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class ChoosePoiMapItem : AUIItemView
{
	[SerializeField]
	private GameObject contentMain;

	[SerializeField]
	private GameObject contentEmpty;

	[SerializeField]
	private Transform contentTips;

	[SerializeField]
	public Toggle toggle;

	[SerializeField]
	public Animation mapStatAni;

	[SerializeField]
	private GameObject contentTagNormal;

	[SerializeField]
	private GameObject contentTagSelect;

	[SerializeField]
	private GameObject contentTagEmpty;

	[SerializeField]
	private GameObject contentNormal;

	[SerializeField]
	private UITextMeshPro txtNormalName;

	[SerializeField]
	private Image imgNormalNumber;

	[SerializeField]
	private UITextMeshPro txtNormalNumber;

	[SerializeField]
	private GameObject contentSpecial;

	[SerializeField]
	private UITextMeshPro txtSpecialName;

	[SerializeField]
	private Image imgSpecialNumber;

	[SerializeField]
	private UITextMeshPro txtSpecialNumber;

	[SerializeField]
	private GameObject goBossTag;

	private bool _isMapItemActive = true;

	private Animation _mapItemAni;

	private const string MapItemAniAniClip_L = "Ani_ChoosePoiLevelWindowController_Item_L";

	private const string MapItemAniAniClip_R = "Ani_ChoosePoiLevelWindowController_Item_R";

	private const string MapItemAniAniClip_Idle = "Ani_ChoosePoiLevelWindowController_Item_Normal";

	private const string MapStatAniAniClip_Normal = "Ani_ChoosePoiLevelWindowController_Item_NoSelect";

	private const string MapStatAniAniClip_Select = "Ani_ChoosePoiLevelWindowController_Item_Select";

	private const string MapStatAniAniClip_Idle = "Ani_ChoosePoiLevelWindowController_Item_Idle";

	private readonly Vector3[] offsetArr = new Vector3[3]
	{
		new Vector3(-250f, -10f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(-250f, -50f, 0f)
	};

	private int m_poiLevelId;

	protected override void OnInit()
	{
		toggle.onValueChanged.AddListener(OnValueChanged);
		_mapItemAni = GetComponent<Animation>();
	}

	protected override void OnOpen()
	{
		toggle.onValueChanged.AddListener(OnValueChanged);
		toggle.SetIsOnWithoutNotify(value: false);
	}

	protected override void OnClose()
	{
		toggle.onValueChanged.RemoveListener(OnValueChanged);
	}

	private void OnValueChanged(bool isOn)
	{
		OnTagChange(isOn);
		if (isOn)
		{
			Signals.Get<ChoosePoiParamSignal>().Dispatch(m_poiLevelId);
		}
		else
		{
			Signals.Get<ChoosePoiParamSignal>().Dispatch(0);
		}
	}

	private void OnTagChange(bool isSelect)
	{
		UIUtils.SetActive(contentTagNormal, !isSelect);
		UIUtils.SetActive(contentTagSelect, isSelect);
		mapStatAni.Play(isSelect ? "Ani_ChoosePoiLevelWindowController_Item_Select" : "Ani_ChoosePoiLevelWindowController_Item_NoSelect");
		string animation = (isSelect ? "Ani_ChoosePoiLevelWindowController_Item_Select" : "Ani_ChoosePoiLevelWindowController_Item_NoSelect");
		mapStatAni.Stop();
		mapStatAni.Play(animation);
	}

	public void SetData(int poiLevelId, int level, int index = 0, bool ignoreToggle = false)
	{
		_isMapItemActive = true;
		_mapItemAni.Stop();
		_mapItemAni.Play("Ani_ChoosePoiLevelWindowController_Item_Normal");
		mapStatAni.Stop();
		mapStatAni.Play("Ani_ChoosePoiLevelWindowController_Item_Idle");
		m_poiLevelId = poiLevelId;
		if (poiLevelId == 0)
		{
			UIUtils.SetActive(contentMain, flag: false);
			UIUtils.SetActive(contentEmpty, flag: true);
			UIUtils.SetActive(contentTagNormal, flag: false);
			UIUtils.SetActive(contentTagSelect, flag: false);
			UIUtils.SetActive(contentTagEmpty, flag: true);
			return;
		}
		UIUtils.SetActive(contentTagEmpty, flag: false);
		int num = 1;
		if (level != 0)
		{
			num = level % 3;
		}
		contentTips.localPosition = offsetArr[num];
		SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get(poiLevelId);
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(sceneGameModeConfig.IdScene);
		bool flag = false;
		Sprite sprite = null;
		if (index > 0)
		{
			flag = true;
			sprite = AssetFacade4Battle.LoadSprite("Assets/GameRes/UI/Battle/Atlas/controllerUI/" + "battle_frm_number.png");
		}
		bool flag2 = level == 0;
		UIUtils.SetActive(contentNormal, !flag2);
		UIUtils.SetActive(contentSpecial, flag2);
		UIUtils.SetActive(goBossTag, flag2);
		if (!flag2)
		{
			txtNormalName.SetText((ulong)baseSceneConfig.Name.Value);
			UIUtils.SetActive(imgNormalNumber.gameObject, flag);
			if (flag)
			{
				imgNormalNumber.sprite = sprite;
				txtNormalNumber.text = IntToStringCache.ToStringCached(index);
			}
		}
		else
		{
			txtSpecialName.SetText((ulong)baseSceneConfig.Name.Value);
			UIUtils.SetActive(imgSpecialNumber.gameObject, flag);
			if (flag)
			{
				imgSpecialNumber.sprite = sprite;
				txtSpecialNumber.text = IntToStringCache.ToStringCached(index);
			}
		}
		toggle.interactable = !flag2;
		if (!ignoreToggle)
		{
			toggle.isOn = flag2;
		}
	}

	public void SetMapActive(bool isActive)
	{
		if (_isMapItemActive != isActive)
		{
			_isMapItemActive = isActive;
			string animation = (_isMapItemActive ? "Ani_ChoosePoiLevelWindowController_Item_L" : "Ani_ChoosePoiLevelWindowController_Item_R");
			_mapItemAni.Stop();
			_mapItemAni.Play(animation);
		}
	}
}
