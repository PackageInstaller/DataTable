using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class AirChaseNodeConfig
{
	public int index;

	public Vector3 location;

	public float monsterFlyTime;

	public AirChaseNodeActionEnum action;

	public string monsterAttackAnim;

	public string playerSuccessAnim;

	public string playerFailAnim;

	public string monsterSuccessAnim;

	public string monsterFailAnim;

	public string cameraBlendAnim;

	public string cameraSuccessAnim;

	public string cameraFailAnim;

	public int storyAlertId;

	public int storySuccessId;

	public int storyFailId;

	public float monsterAttackDelayTime;

	public float playerCameraBlendDelayTime;
}
