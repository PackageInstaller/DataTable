using System;
using System.Reflection;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

internal sealed class CelPointLightSource
{
	private static readonly FieldInfo EffectAsset = typeof(UnitEffectBehaviour).GetField("_effectAsset", BindingFlags.Instance | BindingFlags.NonPublic);

	private readonly PlayableGraph _graph;

	private readonly UnitEffectClip _source;

	private UnitEffectBehaviour _behaviour;

	private Playable _playable;

	private bool _failed;

	public CelPointLightSource(PlayableGraph graph, UnitEffectClip source)
	{
		_graph = graph;
		_source = source;
	}

	public bool TryGetRoot(out GameObject root)
	{
		root = null;
		if (_failed || !_graph.IsValid() || _source == null)
		{
			return false;
		}
		try
		{
			if (_behaviour == null && !FindSource())
			{
				return false;
			}
			if (!_playable.IsValid())
			{
				return false;
			}
			if (EffectAsset == null || EffectAsset.FieldType != typeof(TimelineAssetInfo.TimelineGameObject))
			{
				return Fail("UnitEffectBehaviour._effectAsset 字段缺失或类型变化，请检查代码版本与热更新 DLL 是否一致");
			}
			if (EffectAsset.GetValue(_behaviour) is TimelineAssetInfo.TimelineGameObject { info: not null } timelineGameObject)
			{
				root = timelineGameObject.gameObject;
				return root != null;
			}
			return root != null;
		}
		catch (Exception arg)
		{
			return Fail($"读取本图来源实例失败：{arg}");
		}
	}

	private bool FindSource()
	{
		int num = 0;
		for (int i = 0; i < _graph.GetOutputCount(); i++)
		{
			PlayableOutput output = _graph.GetOutput(i);
			if (!(output.GetReferenceObject() is UnitEffectTrack unitEffectTrack))
			{
				continue;
			}
			int num2 = -1;
			int num3 = 0;
			foreach (TimelineClip clip in unitEffectTrack.GetClips())
			{
				if (clip.asset == _source)
				{
					num2 = num3;
					num++;
				}
				num3++;
			}
			if (num2 >= 0)
			{
				if (num != 1)
				{
					return Fail("来源 Clip 在本图的 UnitEffectTrack 输出中不唯一");
				}
				Playable sourcePlayable = output.GetSourcePlayable();
				int sourceOutputPort = output.GetSourceOutputPort();
				if (!sourcePlayable.IsValid() || sourceOutputPort < 0 || sourceOutputPort >= sourcePlayable.GetInputCount())
				{
					return Fail("来源输出没有有效的轨道输入端口");
				}
				Playable input = sourcePlayable.GetInput(sourceOutputPort);
				while (input.IsValid() && input.GetPlayableType().FullName == "UnityEngine.Timeline.TimeNotificationBehaviour" && input.GetInputCount() == 1)
				{
					input = input.GetInput(0);
				}
				if (!input.IsValid() || input.GetInputCount() != num3)
				{
					return Fail("UnitEffectTrack 的 Clip 顺序与 Mixer 输入数量不匹配");
				}
				_playable = input.GetInput(num2);
				if (!_playable.IsValid() || _playable.GetPlayableType() != typeof(UnitEffectBehaviour))
				{
					return Fail("来源 Clip 没有有效的 UnitEffectBehaviour");
				}
				_behaviour = ((ScriptPlayable<UnitEffectBehaviour>)_playable).GetBehaviour();
			}
		}
		if (num != 1)
		{
			return Fail("本图中找不到来源 Clip 对应的唯一 UnitEffectTrack 输出");
		}
		return true;
	}

	private bool Fail(string message)
	{
		if (!_failed)
		{
			LogGame.LogError("点光来源 Clip[" + ((_source != null) ? _source.name : "已失效") + "]解析失败：" + message);
		}
		_failed = true;
		_behaviour = null;
		return false;
	}
}
