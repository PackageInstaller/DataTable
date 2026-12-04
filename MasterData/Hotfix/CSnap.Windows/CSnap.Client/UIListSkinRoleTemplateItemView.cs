using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListSkinRoleTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public int skinId;

	[SerializeField]
	public Toggle toggle;

	[SerializeField]
	public Image img_skincard1;

	[SerializeField]
	public Image img_skincard2;

	[SerializeField]
	public GameObject content_lock1;

	[SerializeField]
	public GameObject content_lock2;

	[SerializeField]
	public GameObject img_skinon1;

	[SerializeField]
	public GameObject img_skinon2;
}
