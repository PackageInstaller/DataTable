using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Extra/AdvSelectionTimeLimitText")]
public class AdvSelectionTimeLimitText : MonoBehaviour
{
	[SerializeField]
	protected GameObject targetRoot;

	[SerializeField]
	protected Text text;

	protected AdvSelectionTimeLimit timeLimit;

	[SerializeField]
	protected AdvEngine engine;

	public GameObject TargetRoot
	{
		get
		{
			if (targetRoot == null)
			{
				targetRoot = gameObject;
			}
			return targetRoot;
		}
	}

	public Text Target => LHNGKALMHLN.FGHENAKNPKN(this, ref text);

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	private void Awake()
	{
		Engine.SelectionManager.OnBeginWaitInput.AddListener(OnBeginWaitInput);
		Engine.SelectionManager.OnUpdateWaitInput.AddListener(OnUpdateWaitInput);
		Engine.SelectionManager.OnSelected.AddListener(OnSelected);
		Engine.SelectionManager.OnClear.AddListener(OnClear);
		TargetRoot.SetActive(value: false);
	}

	private void OnBeginWaitInput(AdvSelectionManager selection)
	{
		timeLimit = Object.FindObjectOfType<AdvSelectionTimeLimit>();
		if (timeLimit != null)
		{
			TargetRoot.SetActive(value: true);
		}
	}

	private void OnUpdateWaitInput(AdvSelectionManager selection)
	{
		if (TargetRoot.activeSelf && timeLimit != null)
		{
			Target.text = string.Concat(Mathf.CeilToInt(timeLimit.limitTime - timeLimit.TimeCount));
		}
	}

	private void OnSelected(AdvSelectionManager selection)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCA*/;
	}

	private void OnClear(AdvSelectionManager selection)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCA*/;
	}

	public AdvSelectionTimeLimitText()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
