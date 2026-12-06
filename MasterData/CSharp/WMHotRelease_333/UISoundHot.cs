using UnityEngine.UI;

public class UISoundHot : HotBehaviour
{
	public enum TriggerType
	{
		OnClick,
		OnAwake,
		OnEnable
	}

	public enum SoundTag
	{
		ui_default,
		nosound,
		ui_confirm,
		ui_cancel,
		ui_tag,
		ui_tipup,
		ui_tipdown,
		layer_reward,
		layer_star,
		map_flag,
		test2
	}

	public TriggerType soundTriggerType;

	public SoundTag soundTag;

	public string soundLayer = string.Empty;

	private void Awake()
	{
		if (soundTriggerType == TriggerType.OnAwake)
		{
			PlaySound();
		}
		Button component = GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(OnBottonClick);
			return;
		}
		Toggle toggle = GetComponent<Toggle>();
		if (toggle != null)
		{
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				toggle.onValueChanged.AddListener(OnToggleCheck);
			});
		}
	}

	private void OnBottonClick()
	{
		if (soundTriggerType == TriggerType.OnClick)
		{
			PlaySound();
		}
	}

	private void OnToggleCheck(bool check)
	{
		if (soundTriggerType == TriggerType.OnClick && check)
		{
			PlaySound();
		}
	}

	private void OnEnable()
	{
		if (soundTriggerType == TriggerType.OnEnable)
		{
			PlaySound();
		}
	}

	private void PlaySound()
	{
		if (soundTag != SoundTag.nosound)
		{
			string ui = "g_" + soundTag.ToString() + "_Play";
			if (GameAudioManger.Inst != null)
			{
				GameAudioManger.Inst.PlayUIAudioByName(ui);
			}
		}
	}
}
