using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMiniMapPanelController : UIMonoBase
{
	public Transform transView;

	public Image imgPoiLight;

	public Transform transMask;

	public Transform transFrame;

	public Transform transBg;

	public Transform transContainer;

	public Transform transElementContainer;

	public UIButton btnRadar;

	public UIButton btnSwitch;

	public GameObject goSwitchBig;

	public GameObject goSwitchSmal;

	public UIButton btnSpeech;

	public UIButton btnAudioFrequency;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transView = GetUIObjectByIndex<Transform>(0);
		imgPoiLight = GetUIObjectByIndex<Image>(1);
		transMask = GetUIObjectByIndex<Transform>(2);
		transFrame = GetUIObjectByIndex<Transform>(3);
		transBg = GetUIObjectByIndex<Transform>(4);
		transContainer = GetUIObjectByIndex<Transform>(5);
		transElementContainer = GetUIObjectByIndex<Transform>(6);
		btnRadar = GetUIObjectByIndex<UIButton>(7);
		btnSwitch = GetUIObjectByIndex<UIButton>(8);
		goSwitchBig = GetUIObjectByIndex<Transform>(9).gameObject;
		goSwitchSmal = GetUIObjectByIndex<Transform>(10).gameObject;
		btnSpeech = GetUIObjectByIndex<UIButton>(11);
		btnAudioFrequency = GetUIObjectByIndex<UIButton>(12);
	}
}
