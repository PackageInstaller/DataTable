using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class GoldRushTeamScoreTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public UITextMeshPro txt_uploading;

	[SerializeField]
	public UITextMeshPro txt_team;

	[SerializeField]
	public UITextMeshPro txt_teamScore;

	[SerializeField]
	public UITextMeshPro txt_teamFinish;

	[SerializeField]
	public Image img_curTeam;
}
