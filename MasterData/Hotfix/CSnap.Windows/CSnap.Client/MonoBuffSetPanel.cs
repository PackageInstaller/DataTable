using TMPro;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBuffSetPanel : UIMonoBase
{
	public Image imgLight;

	public UIButton btnSetBuffId;

	public TMP_InputField inputBuffId;

	public UIButton btnClearBuffId;

	public UIList listBuffItem;

	public UIButton btnRemoveBuffID;

	public UIButton btnSuperman;

	public UIButton btnRunFast;

	public UIButton btnAttackResetCD;

	public UIButton btnKillSelf;

	public UIButton btnExtendedMagazine;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgLight = GetUIObjectByIndex<Image>(0);
		btnSetBuffId = GetUIObjectByIndex<UIButton>(1);
		inputBuffId = GetUIObjectByIndex<TMP_InputField>(2);
		btnClearBuffId = GetUIObjectByIndex<UIButton>(3);
		listBuffItem = GetUIObjectByIndex<UIList>(4);
		btnRemoveBuffID = GetUIObjectByIndex<UIButton>(5);
		btnSuperman = GetUIObjectByIndex<UIButton>(6);
		btnRunFast = GetUIObjectByIndex<UIButton>(7);
		btnAttackResetCD = GetUIObjectByIndex<UIButton>(8);
		btnKillSelf = GetUIObjectByIndex<UIButton>(9);
		btnExtendedMagazine = GetUIObjectByIndex<UIButton>(10);
	}
}
