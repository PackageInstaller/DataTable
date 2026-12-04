using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSubpackageDownloadUnitItem : UIMonoBase
{
	public UITextMeshPro txtPackageName;

	public UITextMeshPro txtDownload;

	public UIButton btnDownload;

	public UIButton BtnArrow;

	public UIButton BtnPause;

	public Image progress;

	public GameObject pending;

	public override void RegisterUI()
	{
		base.RegisterUI();
	}
}
