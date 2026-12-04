using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSubPackageWindowController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public Transform Content;

	public UIButton btnAllDownloadChange;

	public GameObject downloadLocked;

	public UITextMeshPro txtEnterAllDownload;

	public GameObject EmptyTip;

	public UIButton jumpSettings;

	public Image rewardIcon;

	public UIButton rewardBtn;

	public GameObject rewardLock;

	public UITextMeshPro rewardLockTxt;

	public GameObject reward;

	public UITextMeshPro rewardTxt;

	public override void RegisterUI()
	{
		base.RegisterUI();
	}
}
