using System.Collections.Generic;
using GPUSkinInstancing;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageGPUSkinAnimTrack : MontageTrack
{
	public override void OnLateUpdate(MontageFrameData frameData)
	{
		base.OnLateUpdate(frameData);
		if (m_runningClips.Count == 0 || !(Binding is GPUSkinInstancingPreview gPUSkinInstancingPreview))
		{
			return;
		}
		List<MontageClip> runningClips = m_runningClips;
		MontageGPUSkinAnimClipData montageGPUSkinAnimClipData = runningClips.get_Item(runningClips.Count - 1).ClipData as MontageGPUSkinAnimClipData;
		string currentAnimName = gPUSkinInstancingPreview.GetCurrentAnimName();
		if (montageGPUSkinAnimClipData.animStateName != currentAnimName)
		{
			if (m_runningClips.Count > 1)
			{
				List<MontageClip> runningClips2 = m_runningClips;
				MontageGPUSkinAnimClipData montageGPUSkinAnimClipData2 = runningClips2.get_Item(runningClips2.Count - 2).ClipData as MontageGPUSkinAnimClipData;
				gPUSkinInstancingPreview.PlayAnimation(montageGPUSkinAnimClipData.animStateName, 0f, (float)(montageGPUSkinAnimClipData2.end - montageGPUSkinAnimClipData.start));
			}
			else
			{
				gPUSkinInstancingPreview.PlayAnimation(montageGPUSkinAnimClipData.animStateName);
			}
		}
		else if (frameData.deltaTime == 0f)
		{
			double num = (frameData.curTime - montageGPUSkinAnimClipData.start) / montageGPUSkinAnimClipData.duration;
			gPUSkinInstancingPreview.PlayAnimation(montageGPUSkinAnimClipData.animStateName, (float)num);
		}
		gPUSkinInstancingPreview.Pause(IsPaused);
	}
}
