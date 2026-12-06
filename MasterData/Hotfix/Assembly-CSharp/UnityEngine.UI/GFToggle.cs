using UnityEngine.EventSystems;

namespace UnityEngine.UI;

public class GFToggle : Toggle
{
	public string ToggleBoolean;

	public bool EnabledByUnlockFunc;

	public bool NotSaveSelectedState = true;

	public bool EnabledBySet = true;

	private ButtonSoundController POFIFCBMCEH;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (transition == Transition.Animation)
		{
			animator.SetBool(ToggleBoolean, isOn);
			animator.Update(3f);
		}
	}

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerClick(IKDKPBFGCLO);
		if (POFIFCBMCEH != null)
		{
			if (isOn)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(POFIFCBMCEH.toggleClickOnID);
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK(POFIFCBMCEH.toggleClickOffID);
			}
		}
	}

	public void LIBEDOBEFKF()
	{
		onValueChanged.RemoveAllListeners();
		onValueChanged.AddListener(NNOOAIPJDMF);
		ButtonSoundController[] components = gameObject.GetComponents<ButtonSoundController>();
		if (components != null && components.Length != 0)
		{
			ButtonSoundController[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Start();
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		onValueChanged.AddListener(NNOOAIPJDMF);
		POFIFCBMCEH = GetComponent<ButtonSoundController>();
	}

	public void NNOOAIPJDMF(bool IMBDBDFDNLH)
	{
		if (transition == Transition.Animation)
		{
			animator.SetBool(ToggleBoolean, IMBDBDFDNLH);
		}
	}

	public override void OnSelect(BaseEventData IKDKPBFGCLO)
	{
		if (!NotSaveSelectedState)
		{
			base.OnSelect(IKDKPBFGCLO);
		}
	}
}
