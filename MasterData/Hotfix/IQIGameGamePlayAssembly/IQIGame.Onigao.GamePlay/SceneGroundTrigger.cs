using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(Collider))]
public class SceneGroundTrigger : MonoBehaviour, ISceenTriggerMono, IBetterPrioritizElement
{
	[SerializeField]
	[Header("优先级，优先级越大越优先")]
	private int _priority;

	[SerializeField]
	[Header("地面类型，对应SceneGround表的Id")]
	private int _groundId;

	public int priority => _priority;

	public int groundId => _groundId;
}
