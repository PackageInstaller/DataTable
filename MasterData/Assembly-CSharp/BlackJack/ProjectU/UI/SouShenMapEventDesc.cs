using UnityEngine;

namespace BlackJack.ProjectU.UI;

[DisallowMultipleComponent]
public class SouShenMapEventDesc : YunShanMapEventDescBase
{
	public Transform m_actorDummy;

	public Transform m_countDownDummy;

	public bool m_isOnlyShowItem;

	public bool m_is3DActor;

	public Vector3 m_rotateFor3DActor = new Vector3(0f, 180f, 0f);

	public string m_bubbleGUID;

	public string m_bubbleResPath;

	public string m_actorGUID;

	public string m_actorResPath;

	public bool Is3DActor => m_is3DActor;

	public bool IsOnlyShowItem => m_isOnlyShowItem;
}
