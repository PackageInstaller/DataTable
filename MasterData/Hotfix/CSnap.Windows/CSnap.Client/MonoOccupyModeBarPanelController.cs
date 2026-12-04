using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoOccupyModeBarPanelController : UIMonoBase
{
	public Transform BattlePvpTeamHeadItem;

	public Image imgOccupyFrm;

	public Image imgOccupy;

	public Image imgOccupyBarBack;

	public Image imgOccupyBarForward;

	public UITextMeshPro txtOccupyVictoryProgress1;

	public UITextMeshPro txtOccupyVictoryProgress2;

	public UITextMeshPro txtOccupyProgress;

	public GameObject goFxB;

	public GameObject goFxR;

	public GameObject goTeamM1;

	public UITextMeshPro txtOccupyTeamMember1;

	public GameObject goTeamM2;

	public UITextMeshPro txtOccupyTeamMember2;

	public GameObject goOverTimeProgress;

	public Image imgOccupyOverTimeProgress;

	public GameObject goHand;

	public Transform FxGroup;

	public UITextMeshPro txtOverTime;

	public GameObject goCompete;

	public UITextMeshPro txtCompete;

	public Transform transScoreItem;

	public GameObject goScoreBlueTeam;

	public Image imgNml;

	public Image imgSel;

	public GameObject goScoreRedTeam;

	public UIButton btnOpenScore;

	public override void RegisterUI()
	{
		base.RegisterUI();
		BattlePvpTeamHeadItem = GetUIObjectByIndex<Transform>(0);
		imgOccupyFrm = GetUIObjectByIndex<Image>(10);
		imgOccupy = GetUIObjectByIndex<Image>(11);
		imgOccupyBarBack = GetUIObjectByIndex<Image>(12);
		imgOccupyBarForward = GetUIObjectByIndex<Image>(13);
		txtOccupyVictoryProgress1 = GetUIObjectByIndex<UITextMeshPro>(14);
		txtOccupyVictoryProgress2 = GetUIObjectByIndex<UITextMeshPro>(15);
		txtOccupyProgress = GetUIObjectByIndex<UITextMeshPro>(16);
		goFxB = GetUIObjectByIndex<Transform>(17).gameObject;
		goFxR = GetUIObjectByIndex<Transform>(18).gameObject;
		goTeamM1 = GetUIObjectByIndex<Transform>(19).gameObject;
		txtOccupyTeamMember1 = GetUIObjectByIndex<UITextMeshPro>(20);
		goTeamM2 = GetUIObjectByIndex<Transform>(21).gameObject;
		txtOccupyTeamMember2 = GetUIObjectByIndex<UITextMeshPro>(22);
		goOverTimeProgress = GetUIObjectByIndex<Transform>(23).gameObject;
		imgOccupyOverTimeProgress = GetUIObjectByIndex<Image>(24);
		goHand = GetUIObjectByIndex<Transform>(25).gameObject;
		FxGroup = GetUIObjectByIndex<Transform>(26);
		txtOverTime = GetUIObjectByIndex<UITextMeshPro>(27);
		goCompete = GetUIObjectByIndex<Transform>(28).gameObject;
		txtCompete = GetUIObjectByIndex<UITextMeshPro>(29);
		transScoreItem = GetUIObjectByIndex<Transform>(30);
		goScoreBlueTeam = GetUIObjectByIndex<Transform>(31).gameObject;
		imgNml = GetUIObjectByIndex<Image>(32);
		imgSel = GetUIObjectByIndex<Image>(33);
		goScoreRedTeam = GetUIObjectByIndex<Transform>(34).gameObject;
		btnOpenScore = GetUIObjectByIndex<UIButton>(35);
	}
}
