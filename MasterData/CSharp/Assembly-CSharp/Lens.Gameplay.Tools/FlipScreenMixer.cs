using System.Collections.Generic;
using Lens.Framework.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Azur;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class FlipScreenMixer : PlayableBehaviour
{
	private static FlipScreenManager m_FlipScreenManager;

	private static bool m_IsInit;

	internal IEnumerable<TimelineClip> m_Clips;

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		Release();
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		Init(playerData as GameObject);
		FlipScreenAsset flipScreenAsset = null;
		float num = 0f;
		int num2 = 0;
		foreach (TimelineClip clip in m_Clips)
		{
			FlipScreenAsset behaviour = ((ScriptPlayable<FlipScreenAsset>)playable.GetInput(num2)).GetBehaviour();
			if (behaviour != null)
			{
				_ = clip.asset;
				flipScreenAsset = ((playable.GetInputWeight(num2) > num) ? behaviour : flipScreenAsset);
				num2++;
			}
		}
		if (flipScreenAsset != null)
		{
			FlipScreenManager.SetMode(flipScreenAsset.mode);
		}
		else
		{
			FlipScreenManager.SetMode(FlipScreenMode.None);
		}
	}

	private void Init(GameObject go)
	{
		if (!m_IsInit)
		{
			m_IsInit = true;
			m_FlipScreenManager?.Dispose();
			m_FlipScreenManager = Singleton<FlipScreenManager>.GetInstance();
			m_FlipScreenManager?.Initialize();
			FlipScreenManager.LoadGameobject(go);
		}
	}

	private void Release()
	{
		if (m_IsInit)
		{
			m_IsInit = false;
			m_FlipScreenManager?.Dispose();
		}
	}
}
