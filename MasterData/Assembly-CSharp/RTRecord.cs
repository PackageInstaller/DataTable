using System.Collections.Generic;
using UnityEngine;

public class RTRecord : ScriptableObject
{
	public List<RTRecordFrame> m_frames = new List<RTRecordFrame>();

	public const float m_inteval = 0.2f;
}
