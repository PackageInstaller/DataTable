using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CreateCustomAsset/PhotoFilter/ast_timeline_photofilter_pofile", fileName = "ast_timeline_photofilter_pofile")]
public class TimelineFilterProfile : ScriptableObject
{
	public List<TimelineFilterOption> filterOptions = new List<TimelineFilterOption>();

	public List<VignetteOption> vignetteOptions = new List<VignetteOption>();

	public List<ScratchOption> scratchOptions = new List<ScratchOption>();
}
