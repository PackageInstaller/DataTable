using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using Naninovel;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class CUDialogTip : CustomUI
{
	[Header("区域提示")]
	public GameObject uiObj_areaTip;

	public Text uiText_area;

	public Text uiText_areaName;

	public Text uiText_en_area;

	public Animation area_tip_ani;

	[Header("新名词提示")]
	public GameObject uiObj_nameTip;

	public Text uiText_name;

	public GameObject uiObj_nameDetail;

	public GameObject uiObj_containIcon;

	public GameObject uiObj_noIcon;

	public Text uiText_nameTitle1;

	public Text uiText_nameDes1;

	public Image uiImg_name;

	public Text uiText_nameTitle2;

	public Text uiText_nameDes2;

	public Animation name_tip_ani;

	public Animation name_detail_ani;

	[Header("角色提示")]
	public GameObject uiObj_charNameTip;

	public Text uiText_charName;

	public Text uiText_charEnName;

	public Text uiText_charDes;

	public Animation charName_tip_ani;

	private GameData_NameInfo _gamedata_nameInfo;

	private bool autoPlayActive;

	private bool _init;

	public override void Show()
	{
		base.Show();
		if (!_init)
		{
			hideAreaTip();
			hideNameTip();
			hideNameDetail();
			hideCharNameTip();
			_init = true;
		}
	}

	public override void Hide()
	{
		base.Hide();
		hideAreaTip();
		hideNameTip();
		hideNameDetail();
		hideCharNameTip();
	}

	public void ShowAreaTip(string area, string name, string en_area)
	{
		uiObj_areaTip.SetActive(value: true);
		uiText_area.text = area;
		uiText_areaName.text = name;
		uiText_en_area.text = en_area;
		area_tip_ani.Play();
	}

	public void HideAreaTip()
	{
		AnimationClip clip = area_tip_ani.GetClip("Dialogue_AreaTipHide");
		if (clip != null)
		{
			area_tip_ani.Play(clip.name);
			Invoke("hideAreaTip", clip.length);
		}
		else
		{
			hideAreaTip();
		}
	}

	private void hideAreaTip()
	{
		uiObj_areaTip.SetActive(value: false);
	}

	public void ShowNameTip(int id)
	{
		_gamedata_nameInfo = Singleton<DataHub>.Get().GetData<GameData_NameInfo>(id);
		if (_gamedata_nameInfo != null)
		{
			uiObj_nameTip.SetActive(value: true);
			uiText_name.text = _gamedata_nameInfo.name;
			name_tip_ani.Play();
		}
	}

	public void HideNameTip()
	{
		AnimationClip clip = name_tip_ani.GetClip("Dialogue_NameTipHide");
		if (clip != null)
		{
			name_tip_ani.Play(clip.name);
			Invoke("hideNameTip", clip.length);
		}
		else
		{
			hideNameTip();
		}
	}

	private void hideNameTip()
	{
		uiObj_nameTip.SetActive(value: false);
	}

	public void CB_ClickShowNameDetail()
	{
		if (_gamedata_nameInfo != null)
		{
			IScriptPlayer service = Engine.GetService<IScriptPlayer>();
			autoPlayActive = service.AutoPlayActive;
			service.SetAutoPlayEnabled(enabled: false);
			uiObj_nameDetail.SetActive(value: true);
			if (string.IsNullOrEmpty(_gamedata_nameInfo.icon))
			{
				uiObj_containIcon.SetActive(value: false);
				uiObj_noIcon.SetActive(value: true);
				uiText_nameTitle2.text = _gamedata_nameInfo.name;
				uiText_nameDes2.text = _gamedata_nameInfo.des;
			}
			else
			{
				uiObj_containIcon.SetActive(value: true);
				uiObj_noIcon.SetActive(value: false);
				uiImg_name.sprite = Resources.Load<Sprite>("Naninovel/CustomRes/NameTip/" + _gamedata_nameInfo.icon);
				uiText_nameTitle1.text = _gamedata_nameInfo.name;
				uiText_nameDes1.text = _gamedata_nameInfo.des;
			}
			name_detail_ani.Play();
		}
	}

	public void CB_ClickHideNameDetail()
	{
		if (!name_detail_ani.isPlaying)
		{
			AnimationClip clip = name_detail_ani.GetClip("Dialogue_NameTipDetailHide");
			if (clip != null)
			{
				name_detail_ani.Play(clip.name);
				Invoke("hideNameDetail", clip.length);
			}
			else
			{
				hideNameDetail();
			}
		}
	}

	private void hideNameDetail()
	{
		uiObj_nameDetail.SetActive(value: false);
		Engine.GetService<IScriptPlayer>().SetAutoPlayEnabled(autoPlayActive);
	}

	public void ShowCharNameTip(string name, string en_name, string des)
	{
		uiObj_charNameTip.SetActive(value: true);
		uiText_charName.text = name;
		uiText_charEnName.text = en_name;
		uiText_charDes.text = des;
		charName_tip_ani.Play();
	}

	public void HideCharNameTip()
	{
		AnimationClip clip = charName_tip_ani.GetClip("Dialogue_CharNameTipHide");
		if (clip != null)
		{
			charName_tip_ani.Play(clip.name);
			Invoke("hideCharNameTip", clip.length);
		}
		else
		{
			hideCharNameTip();
		}
	}

	private void hideCharNameTip()
	{
		uiObj_charNameTip.SetActive(value: false);
	}
}
