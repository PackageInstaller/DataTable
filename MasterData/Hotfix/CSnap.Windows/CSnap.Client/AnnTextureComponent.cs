using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

internal struct AnnTextureComponent(RawImage img, Transform trans, AnnounceImageType type)
{
	public RawImage rawImg = img;

	public Transform waitingTrans = trans;

	public AnnounceImageType annType = type;
}
