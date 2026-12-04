using UnityEngine;

public class AirBoxGroupCenter : MonoBehaviour
{
	[Header("组ID,用于Flow控制开关,由父节点名称自动解析")]
	public int GroupID;

	[Header("允许方向为进入")]
	public bool IsEnterAllowed = true;
}
