using UnityEngine;

public class BattleGameSettingCtrl : HotBehaviour
{
	public GameObject[] cameraModelSelects;

	public GameObject[] qualitySelectGOs;

	private int _cameraModelChoseIndex = -1;

	private bool _cutInOn = true;

	public GameObject cutInOn;

	public GameObject cutInOff;

	public void Init()
	{
		_cameraModelChoseIndex = int.Parse(Cookie.GetPublic("BattleCameraLensSet", "1"));
		ChangeCameraModelSelectShow(_cameraModelChoseIndex);
		ChangeQualitySelectShow(HotQualitySetting.CurQualityLevel);
		_cutInOn = CutInOn();
		ShowCutInSelect(_cutInOn);
	}

	public void OnClickModel1()
	{
		OnClickCameraModel(0);
	}

	public void OnClickModel2()
	{
		OnClickCameraModel(1);
	}

	public void OnClickModel3()
	{
		OnClickCameraModel(2);
	}

	private void OnClickCameraModel(int index)
	{
		if (_cameraModelChoseIndex != index)
		{
			GameCamera.inst.SetCameraTemplete(index);
			_cameraModelChoseIndex = index;
			ChangeCameraModelSelectShow(index);
		}
	}

	private void ChangeCameraModelSelectShow(int index)
	{
		for (int i = 0; i < cameraModelSelects.Length; i++)
		{
			cameraModelSelects[i].SetActive(i == index);
		}
	}

	public void OnClickLow()
	{
		HotQualitySetting.SetQualityLevel(QualityLevel.Low);
		MapRender.ProcessQuality(QualityLevel.Low);
		ChangeQualitySelectShow(QualityLevel.Low);
	}

	public void OnClickMid()
	{
		HotQualitySetting.SetQualityLevel(QualityLevel.Mid);
		MapRender.ProcessQuality(QualityLevel.Mid);
		ChangeQualitySelectShow(QualityLevel.Mid);
	}

	public void OnClickHigh()
	{
		HotQualitySetting.SetQualityLevel(QualityLevel.High);
		MapRender.ProcessQuality(QualityLevel.High);
		ChangeQualitySelectShow(QualityLevel.High);
	}

	private void ChangeQualitySelectShow(QualityLevel ql)
	{
		for (int i = 0; i < qualitySelectGOs.Length; i++)
		{
			qualitySelectGOs[i].SetActive(i == (int)ql);
		}
	}

	public void OnClickCutin()
	{
		_cutInOn = !_cutInOn;
		Cookie.SetPublic("SkillCutInSet", (!_cutInOn) ? "0" : "1");
		ShowCutInSelect(_cutInOn);
	}

	private void ShowCutInSelect(bool select)
	{
		cutInOn.SetActive(select);
		cutInOff.SetActive(!select);
	}

	public static bool CutInOn()
	{
		return Cookie.GetPublic("SkillCutInSet", "1") == "1";
	}
}
