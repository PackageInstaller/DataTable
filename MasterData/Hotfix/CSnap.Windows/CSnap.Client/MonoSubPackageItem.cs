using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSubPackageItem : UIMonoBase
{
	public UITextMeshPro txtPackageName;

	public UITextMeshPro txtDownload;

	public UIButton btnExpand;

	public GameObject expandOn;

	public GameObject expandOff;

	public UIButton btnDownload;

	public UIButton BtnArrow;

	public UIButton BtnPause;

	public Image progress;

	public UITextMeshPro btnDownloadDesc;

	public UITextMeshPro btnArrowDesc;

	public UITextMeshPro btnPauseDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
	}
}
