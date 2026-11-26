using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Managers.Avatar;

public class OverlayViewer : MonoBehaviour
{
	public TextureMerge TextureMergePrefab;

	public SlotDataAsset SlotDataAsset;

	public OverlayDataAsset BaseOverlay;

	public List<OverlayDataAsset> Overlays = new List<OverlayDataAsset>();

	public RawImage ImageViewer;

	public GameObject AnnoyingPanel;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
