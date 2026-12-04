using TMPro;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBulletSetPanel : UIMonoBase
{
	public Image imglight;

	public Button btnsetBulletId;

	public TMP_InputField inputbulletId;

	public Button btnclearBulletId;

	public TextMeshProUGUI txtcurrentBulletId;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imglight = GetUIObjectByIndex<Image>(0);
		btnsetBulletId = GetUIObjectByIndex<Button>(1);
		inputbulletId = GetUIObjectByIndex<TMP_InputField>(2);
		btnclearBulletId = GetUIObjectByIndex<Button>(3);
		txtcurrentBulletId = GetUIObjectByIndex<TextMeshProUGUI>(4);
	}
}
