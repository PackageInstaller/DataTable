using UnityEngine;
using UnityEngine.UI;

public class PSGamepadButton : MonoBehaviour
{
	public Button targetButton;

	public Transform PSKey;

	public Transform XBoxKey;

	public Text targetText;

	private Text EADDNGCNBDA;

	public bool showPCButton = true;

	public JADKFKFGOGA gamepadKey;

	private void Awake()
	{
		PSKey.KJKHOEOBEPE(JLDANEKNAAH: false);
		XBoxKey.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (PSKey != null)
		{
			EADDNGCNBDA = PSKey.GetComponentInChildren<Text>(includeInactive: true);
		}
	}

	public void LDBOEPEKOOO()
	{
		PSKey.KJKHOEOBEPE(JLDANEKNAAH: false);
		XBoxKey.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (PSKey != null)
		{
			EADDNGCNBDA = PSKey.GetComponentInChildren<Text>(includeInactive: true);
		}
		if (EADDNGCNBDA != null && targetText != null)
		{
			EADDNGCNBDA.text = targetText.text;
			EADDNGCNBDA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EADDNGCNBDA.font = targetText.font;
		}
		if (KBEBLHEANKM.JMCMDBIOGOP())
		{
			PSKey.KJKHOEOBEPE(JLDANEKNAAH: true);
			targetButton.KJKHOEOBEPE(showPCButton);
		}
	}
}
