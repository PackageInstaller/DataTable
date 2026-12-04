using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public interface IDamageInfoUI
{
	FCreateDamageTextInfo CreateDamageTextInfo(ApplyDamageInfo damageInfo, Vector3 positionOptional = default(Vector3));
}
