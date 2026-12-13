using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.XR;

public class VRSupport
{
	private static Queue<Action> commands = new Queue<Action>();

	public VRSupport()
	{
		commands = new Queue<Action>();
	}

	public void ClearCommands()
	{
		commands.Clear();
	}

	public void PeekCommand()
	{
		if (commands != null && commands.Count > 0)
		{
			UnityEngine.Debug.Log("command executed " + commands.Count);
			commands.Peek()();
		}
	}

	public object isVRSupported(List<object> _1)
	{
		return XRSettings.loadedDeviceName.Equals("CARDBOARD");
	}

	public object IsQueueEmpty(List<object> _1)
	{
		UnityEngine.Debug.Log("Checking queue");
		if (commands != null && commands.Count > 0)
		{
			return null;
		}
		Thread.Sleep(1000);
		if (commands != null && commands.Count > 0)
		{
			return null;
		}
		return commands.Count;
	}

	public object RotateObject(List<object> _1)
	{
		float x = Convert.ToSingle(_1.get_Item(0));
		float y = Convert.ToSingle(_1.get_Item(1));
		float z = Convert.ToSingle(_1.get_Item(2));
		float speed = 0f;
		if (_1.Count > 5)
		{
			speed = Convert.ToSingle(_1.get_Item(5));
		}
		Vector3 mousePosition = new Vector3(x, y, z);
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject cameraContainer in array)
		{
			if (!cameraContainer.name.Equals(_1.get_Item(3)))
			{
				continue;
			}
			GameObject[] array2 = UnityEngine.Object.FindObjectsOfType<GameObject>();
			foreach (GameObject cameraFollower in array2)
			{
				if (!cameraFollower.name.Equals(_1.get_Item(4)))
				{
					continue;
				}
				lock (commands)
				{
					commands.Enqueue(() =>
					{
						recoverOffset(cameraFollower, cameraContainer, speed);
					});
				}
				lock (commands)
				{
					Quaternion currentRotation = cameraContainer.transform.rotation;
					commands.Enqueue(() =>
					{
						rotate(cameraContainer, currentRotation, mousePosition, speed);
					});
				}
				return true;
			}
			return true;
		}
		return false;
	}

	public object ObjectLookAt(List<object> _1)
	{
		float speed = 0f;
		if (_1.Count > 3)
		{
			speed = Convert.ToSingle(_1.get_Item(3));
		}
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject toLookAt in array)
		{
			if (!toLookAt.name.Equals(_1.get_Item(0)))
			{
				continue;
			}
			GameObject[] array2 = UnityEngine.Object.FindObjectsOfType<GameObject>();
			foreach (GameObject cameraContainer in array2)
			{
				if (!cameraContainer.name.Equals(_1.get_Item(1)))
				{
					continue;
				}
				GameObject[] array3 = UnityEngine.Object.FindObjectsOfType<GameObject>();
				foreach (GameObject cameraFollower in array3)
				{
					if (!cameraFollower.name.Equals(_1.get_Item(2)))
					{
						continue;
					}
					lock (commands)
					{
						commands.Enqueue(() =>
						{
							recoverOffset(cameraFollower, cameraContainer, speed);
						});
					}
					lock (commands)
					{
						commands.Enqueue(() =>
						{
							objectLookAt(cameraContainer, toLookAt, speed);
						});
					}
					return true;
				}
			}
		}
		return false;
	}

	protected void rotate(GameObject _1, Quaternion _1, Vector3 _1, float _1)
	{
		UnityEngine.Debug.Log("rotating");
		if (!RotateObject(_1, _1, _1, _1))
		{
			lock (commands)
			{
				commands.Dequeue();
			}
		}
	}

	protected void objectLookAt(GameObject _1, GameObject _1, float _1)
	{
		UnityEngine.Debug.Log("looking at " + _1.name);
		UnityEngine.Debug.Log("from " + _1.name);
		if (!ObjectLookAtObject(_1, _1, _1))
		{
			lock (commands)
			{
				commands.Dequeue();
			}
		}
	}

	protected void recoverOffset(GameObject _1, GameObject _1, float _1)
	{
		UnityEngine.Debug.Log("recovering " + _1.name);
		if (!ObjectRecoverOffset(_1, _1, _1))
		{
			lock (commands)
			{
				commands.Dequeue();
			}
		}
	}

	protected bool RotateObject(Quaternion _1, Vector3 _1, GameObject _1, float _1 = 0.125f)
	{
		if (null == _1)
		{
			return false;
		}
		float x = _1.eulerAngles.x + _1.x;
		float y = _1.eulerAngles.y + _1.y;
		float z = _1.eulerAngles.z + _1.z;
		Quaternion b = Quaternion.Euler(new Vector3(x, y, z));
		_1.transform.rotation = Quaternion.Lerp(_1.transform.rotation, b, _1 * Time.deltaTime);
		if (Quaternion.Angle(_1.transform.rotation, b) == 0f)
		{
			return false;
		}
		return true;
	}

	protected bool ObjectLookAtObject(GameObject _1, GameObject _1, float _1 = 0.125f)
	{
		if (null == _1 || null == _1)
		{
			UnityEngine.Debug.Log("exception - item null");
			return false;
		}
		Quaternion b = Quaternion.LookRotation(_1.transform.position - _1.transform.localPosition);
		_1.transform.rotation = Quaternion.Lerp(_1.transform.rotation, b, _1 * Time.deltaTime);
		if (Quaternion.Angle(_1.transform.rotation, b) == 0f)
		{
			return false;
		}
		return true;
	}

	protected bool ObjectRecoverOffset(GameObject _1, GameObject _1, float _1 = 0.125f)
	{
		if (null == _1)
		{
			UnityEngine.Debug.Log("exception - item null");
			return false;
		}
		Quaternion localRotation = Camera.main.transform.localRotation;
		Quaternion b = new Quaternion(0f - localRotation.x, 0f - localRotation.y, 0f - localRotation.z, localRotation.w);
		_1.transform.localRotation = Quaternion.Lerp(_1.transform.localRotation, b, _1 * Time.deltaTime);
		if (Quaternion.Angle(_1.transform.localRotation, b) == 0f)
		{
			return false;
		}
		return true;
	}
}
