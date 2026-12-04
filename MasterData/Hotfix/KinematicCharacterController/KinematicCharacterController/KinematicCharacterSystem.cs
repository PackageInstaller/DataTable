using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

namespace KinematicCharacterController;

[DefaultExecutionOrder(-100)]
public class KinematicCharacterSystem : MonoBehaviour, IKinematicCharacterControllerSystem
{
	public enum ETickType
	{
		TickAll,
		TickCharacter,
		TickNormal
	}

	private static KinematicCharacterSystem _instance;

	public static List<KinematicCharacterMotor> CharacterCustomMotors = new List<KinematicCharacterMotor>();

	public static List<KinematicCharacterMotor> NormalKccMotors = new List<KinematicCharacterMotor>();

	public static List<KinematicCharacterMotor> AllKccMotors = new List<KinematicCharacterMotor>();

	public static List<PhysicsMover> PhysicsMovers = new List<PhysicsMover>();

	private static float _lastCustomInterpolationStartTime = -1f;

	private static float _lastCustomInterpolationDeltaTime = -1f;

	public static KCCSettings Settings;

	public static void EnsureCreation()
	{
		if (_instance == null)
		{
			GameObject gameObject = new GameObject("KinematicCharacterSystem");
			_instance = gameObject.AddComponent<KinematicCharacterSystem>();
			gameObject.hideFlags = HideFlags.NotEditable;
			_instance.hideFlags = HideFlags.NotEditable;
			Settings = ScriptableObject.CreateInstance<KCCSettings>();
			Settings.Interpolate = false;
			Settings.AutoSimulation = false;
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	public static KinematicCharacterSystem GetInstance()
	{
		return _instance;
	}

	public static void SetCharacterMotorsCapacity(int capacity)
	{
		if (capacity < AllKccMotors.Count)
		{
			capacity = AllKccMotors.Count;
		}
		AllKccMotors.Capacity = capacity;
	}

	public static void RegisterCharacterMotor(KinematicCharacterMotor motor)
	{
		if (motor.CustomKeepTickable)
		{
			if (!CharacterCustomMotors.Contains(motor))
			{
				CharacterCustomMotors.Add(motor);
			}
		}
		else if (!NormalKccMotors.Contains(motor))
		{
			NormalKccMotors.Add(motor);
		}
		if (!AllKccMotors.Contains(motor))
		{
			AllKccMotors.Add(motor);
		}
	}

	public static void UnregisterCharacterMotor(KinematicCharacterMotor motor)
	{
		if (motor.CustomKeepTickable)
		{
			if (CharacterCustomMotors.Contains(motor))
			{
				CharacterCustomMotors.Remove(motor);
			}
		}
		else if (NormalKccMotors.Contains(motor))
		{
			NormalKccMotors.Remove(motor);
		}
		if (AllKccMotors.Contains(motor))
		{
			AllKccMotors.Remove(motor);
		}
	}

	public static void SetPhysicsMoversCapacity(int capacity)
	{
		if (capacity < PhysicsMovers.Count)
		{
			capacity = PhysicsMovers.Count;
		}
		PhysicsMovers.Capacity = capacity;
	}

	public static void RegisterPhysicsMover(PhysicsMover mover)
	{
		PhysicsMovers.Add(mover);
		mover.Rigidbody.interpolation = RigidbodyInterpolation.None;
	}

	public static void UnregisterPhysicsMover(PhysicsMover mover)
	{
		PhysicsMovers.Remove(mover);
	}

	private void OnDisable()
	{
		Object.Destroy(gameObject);
	}

	private void Awake()
	{
		_instance = this;
	}

	public void OnSystemUpdate(float dt, int intETickType)
	{
		ETickType tickType = ETickType.TickAll;
		if (intETickType >= 0 && intETickType <= 2)
		{
			tickType = (ETickType)intETickType;
		}
		ManualUpdate(dt, tickType);
	}

	public static void ManualUpdate(float deltaTime, ETickType tickType)
	{
		if (Settings == null)
		{
			return;
		}
		if (Settings.Interpolate)
		{
			switch (tickType)
			{
			case ETickType.TickAll:
				PreSimulationInterpolationUpdate(AllKccMotors, PhysicsMovers);
				break;
			case ETickType.TickCharacter:
				PreSimulationInterpolationUpdate(CharacterCustomMotors, PhysicsMovers);
				break;
			case ETickType.TickNormal:
				PreSimulationInterpolationUpdate(NormalKccMotors, null);
				break;
			}
		}
		switch (tickType)
		{
		case ETickType.TickAll:
			Simulate(deltaTime, AllKccMotors, PhysicsMovers);
			break;
		case ETickType.TickCharacter:
			Simulate(deltaTime, CharacterCustomMotors, PhysicsMovers);
			break;
		case ETickType.TickNormal:
			Simulate(deltaTime, NormalKccMotors, null);
			break;
		}
		if (Settings.Interpolate)
		{
			switch (tickType)
			{
			case ETickType.TickAll:
				PostSimulationInterpolationUpdate(deltaTime, AllKccMotors, PhysicsMovers);
				break;
			case ETickType.TickCharacter:
				PostSimulationInterpolationUpdate(deltaTime, CharacterCustomMotors, PhysicsMovers);
				break;
			case ETickType.TickNormal:
				PostSimulationInterpolationUpdate(deltaTime, NormalKccMotors, null);
				break;
			}
		}
	}

	public static void InterpolationUpdate()
	{
		if (!(Settings == null) && Settings.Interpolate)
		{
			CustomInterpolationUpdate();
		}
	}

	public static void PreSimulationInterpolationUpdate(List<KinematicCharacterMotor> motors, List<PhysicsMover> movers)
	{
		if (motors == null)
		{
			return;
		}
		for (int i = 0; i < motors.Count; i++)
		{
			KinematicCharacterMotor kinematicCharacterMotor = motors.get_Item(i);
			if (kinematicCharacterMotor.IsKccMotorTickable)
			{
				kinematicCharacterMotor.InitialTickPosition = kinematicCharacterMotor.TransientPosition;
				kinematicCharacterMotor.InitialTickRotation = kinematicCharacterMotor.TransientRotation;
				kinematicCharacterMotor.Transform.SetPositionAndRotation(kinematicCharacterMotor.TransientPosition, kinematicCharacterMotor.TransientRotation);
			}
		}
		if (movers != null)
		{
			for (int j = 0; j < movers.Count; j++)
			{
				PhysicsMover physicsMover = movers.get_Item(j);
				physicsMover.InitialTickPosition = physicsMover.TransientPosition;
				physicsMover.InitialTickRotation = physicsMover.TransientRotation;
				physicsMover.Transform.SetPositionAndRotation(physicsMover.TransientPosition, physicsMover.TransientRotation);
				physicsMover.Rigidbody.position = physicsMover.TransientPosition;
				physicsMover.Rigidbody.rotation = physicsMover.TransientRotation;
			}
		}
	}

	public static void Simulate(float deltaTime, List<KinematicCharacterMotor> motors, List<PhysicsMover> movers, ETickType tickType = ETickType.TickAll)
	{
		int num = 0;
		if (movers != null)
		{
			num = movers.Count;
			for (int i = 0; i < num; i++)
			{
				movers.get_Item(i).VelocityUpdate(deltaTime);
			}
		}
		int num2 = 0;
		if (motors != null)
		{
			num2 = motors.Count;
			for (int j = 0; j < num2; j++)
			{
				KinematicCharacterMotor kinematicCharacterMotor = motors.get_Item(j);
				if (kinematicCharacterMotor.IsKccMotorTickable)
				{
					kinematicCharacterMotor.UpdatePhase1(deltaTime);
				}
			}
		}
		if (num > 0)
		{
			for (int k = 0; k < num; k++)
			{
				PhysicsMover physicsMover = movers.get_Item(k);
				physicsMover.Transform.SetPositionAndRotation(physicsMover.TransientPosition, physicsMover.TransientRotation);
				physicsMover.Rigidbody.position = physicsMover.TransientPosition;
				physicsMover.Rigidbody.rotation = physicsMover.TransientRotation;
			}
		}
		if (num2 <= 0)
		{
			return;
		}
		for (int l = 0; l < num2; l++)
		{
			KinematicCharacterMotor kinematicCharacterMotor2 = motors.get_Item(l);
			if (kinematicCharacterMotor2.IsKccMotorTickable)
			{
				kinematicCharacterMotor2.UpdatePhase2(deltaTime);
				kinematicCharacterMotor2.Transform.SetPositionAndRotation(kinematicCharacterMotor2.TransientPosition, kinematicCharacterMotor2.TransientRotation);
			}
		}
	}

	public static void PostSimulationInterpolationUpdate(float deltaTime, List<KinematicCharacterMotor> motors, List<PhysicsMover> movers, ETickType tickType = ETickType.TickAll)
	{
		_lastCustomInterpolationStartTime = Time.time;
		_lastCustomInterpolationDeltaTime = deltaTime;
		for (int i = 0; i < motors.Count; i++)
		{
			KinematicCharacterMotor kinematicCharacterMotor = motors.get_Item(i);
			kinematicCharacterMotor.Transform.SetPositionAndRotation(kinematicCharacterMotor.InitialTickPosition, kinematicCharacterMotor.InitialTickRotation);
		}
		for (int j = 0; j < movers.Count; j++)
		{
			PhysicsMover physicsMover = movers.get_Item(j);
			if (physicsMover.MoveWithPhysics)
			{
				physicsMover.Rigidbody.position = physicsMover.InitialTickPosition;
				physicsMover.Rigidbody.rotation = physicsMover.InitialTickRotation;
				physicsMover.Rigidbody.MovePosition(physicsMover.TransientPosition);
				physicsMover.Rigidbody.MoveRotation(physicsMover.TransientRotation);
			}
			else
			{
				physicsMover.Rigidbody.position = physicsMover.TransientPosition;
				physicsMover.Rigidbody.rotation = physicsMover.TransientRotation;
			}
		}
	}

	private static void CustomInterpolationUpdate()
	{
		float t = Mathf.Clamp01((Time.time - _lastCustomInterpolationStartTime) / _lastCustomInterpolationDeltaTime);
		for (int i = 0; i < AllKccMotors.Count; i++)
		{
			KinematicCharacterMotor kinematicCharacterMotor = AllKccMotors.get_Item(i);
			kinematicCharacterMotor.Transform.SetPositionAndRotation(Vector3.Lerp(kinematicCharacterMotor.InitialTickPosition, kinematicCharacterMotor.TransientPosition, t), Quaternion.Slerp(kinematicCharacterMotor.InitialTickRotation, kinematicCharacterMotor.TransientRotation, t));
		}
		for (int j = 0; j < PhysicsMovers.Count; j++)
		{
			PhysicsMover physicsMover = PhysicsMovers.get_Item(j);
			physicsMover.Transform.SetPositionAndRotation(Vector3.Lerp(physicsMover.InitialTickPosition, physicsMover.TransientPosition, t), Quaternion.Slerp(physicsMover.InitialTickRotation, physicsMover.TransientRotation, t));
			Vector3 position = physicsMover.Transform.position;
			Quaternion rotation = physicsMover.Transform.rotation;
			physicsMover.PositionDeltaFromInterpolation = position - physicsMover.LatestInterpolationPosition;
			physicsMover.RotationDeltaFromInterpolation = Quaternion.Inverse(physicsMover.LatestInterpolationRotation) * rotation;
			physicsMover.LatestInterpolationPosition = position;
			physicsMover.LatestInterpolationRotation = rotation;
		}
	}
}
