using System.Text;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class SideTipsItemView : AUIItemView
{
	[SerializeField]
	public Animation anim;

	[SerializeField]
	public Image icon;

	[SerializeField]
	public UITextMeshPro txtDesc;

	[SerializeField]
	public UIImageSlider slider;

	private SideTipData _data;

	private float _duration;

	private static StringBuilder s_sb = new StringBuilder();

	public int state { get; private set; }

	public void OnCreate(SideTipData data)
	{
		_data = data;
		_duration = 0f;
		state = 0;
		if (_data.Type == 3 && _data.iParam1 != 0)
		{
			ModelTask model = ModelFacade4Lobby.GetModel<ModelTask>();
			if (model.TryGetTaskInfo(_data.iParam1, out var taskinfo) && model.TryGetTaskTBInfo(_data.iParam1, out var taskUIInfo))
			{
				s_sb.Length = 0;
				int num = ((taskUIInfo.targets.Count == 0) ? taskinfo.progress : taskUIInfo.targets.get_Item(0));
				s_sb.AppendFormat($"{UIUtils.GetLanguageText((int)taskUIInfo.content)}({taskinfo.progress}/{num})");
				txtDesc.SetText(s_sb.ToString());
				slider.Value = ((num == 0) ? 1f : ((float)taskinfo.progress / (float)num));
			}
			else
			{
				txtDesc.SetText((ulong)_data.Title);
			}
		}
		else
		{
			UIUtils.SetImageAsync(_data.Icon, icon);
			txtDesc.SetText((ulong)_data.Title);
		}
	}

	public void DoRefresh(float deltaTime)
	{
		if (state == 0)
		{
			anim.Play();
			if (_data.Type == 1)
			{
				AudioManager.Instance.PostVFXEvent("play_ui_outside_message_in");
			}
			state = 1;
		}
		else if (state == 1)
		{
			if (!anim.isPlaying)
			{
				_duration += deltaTime;
			}
			if (_duration >= 1f)
			{
				anim.Play("Ani_SideTipsPanelController_Out");
				state = 2;
			}
		}
		else if (state == 2 && !anim.isPlaying)
		{
			state = 3;
		}
	}
}
