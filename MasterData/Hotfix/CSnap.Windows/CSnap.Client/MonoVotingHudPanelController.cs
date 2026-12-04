using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoVotingHudPanelController : UIMonoBase
{
	public Transform connectVoting;

	public Slider sliderCutDownTime;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtMapName;

	public UITextMeshPro txtMapDifficulty;

	public Transform contentModule;

	public UIList listModule;

	public Toggle toggleConfirmed;

	public override void RegisterUI()
	{
		base.RegisterUI();
		connectVoting = GetUIObjectByIndex<Transform>(0);
		sliderCutDownTime = GetUIObjectByIndex<Slider>(1);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(2);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(3);
		txtMapDifficulty = GetUIObjectByIndex<UITextMeshPro>(4);
		contentModule = GetUIObjectByIndex<Transform>(5);
		listModule = GetUIObjectByIndex<UIList>(6);
		toggleConfirmed = GetUIObjectByIndex<Toggle>(7);
	}
}
