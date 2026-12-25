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

	public object isVRSupported(List<object> p1)
	{
		return XRSettings.loadedDeviceName.Equals("CARDBOARD");
	}

	public object IsQueueEmpty(List<object> p1)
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

	public object RotateObject(List<object> p1)
	{
		float x = Convert.ToSingle(p1.get_Item(0));
		float y = Convert.ToSingle(p1.get_Item(1));
		float z = Convert.ToSingle(p1.get_Item(2));
		float speed = 0f;
		if (p1.Count > 5)
		{
			speed = Convert.ToSingle(p1.get_Item(5));
		}
		Vector3 mousePosition = new Vector3(x, y, z);
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject cameraContainer in array)
		{
			if (!cameraContainer.name.Equals(p1.get_Item(3)))
			{
				continue;
			}
			GameObject[] array2 = UnityEngine.Object.FindObjectsOfType<GameObject>();
			foreach (GameObject cameraFollower in array2)
			{
				if (!cameraFollower.name.Equals(p1.get_Item(4)))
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

	public object ObjectLookAt(List<object> p1)
	{
		float speed = 0f;
		if (p1.Count > 3)
		{
			speed = Convert.ToSingle(p1.get_Item(3));
		}
		GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
		foreach (GameObject toLookAt in array)
		{
			if (!toLookAt.name.Equals(p1.get_Item(0)))
			{
				continue;
			}
			GameObject[] array2 = UnityEngine.Object.FindObjectsOfType<GameObject>();
			foreach (GameObject cameraContainer in array2)
			{
				if (!cameraContainer.name.Equals(p1.get_Item(1)))
				{
					continue;
				}
				GameObject[] array3 = UnityEngine.Object.FindObjectsOfType<GameObject>();
				foreach (GameObject cameraFollower in array3)
				{
					if (!cameraFollower.name.Equals(p1.get_Item(2)))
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

	protected void rotate(GameObject p1, Quaternion p2, Vector3 p3, float p4)
	{
		UnityEngine.Debug.Log("rotating");
		if (!RotateObject(p2, p3, p1, p4))
		{
			lock (commands)
			{
				commands.Dequeue();
			}
		}
	}

	protected void objectLookAt(GameObject p1, GameObject p2, float p3)
	{
		UnityEngine.Debug.Log("looking at " + p2.name);
		UnityEngine.Debug.Log("from " + p1.name);
		if (!ObjectLookAtObject(p2, p1, p3))
		{
			lock (commands)
			{
				commands.Dequeue();
			}
		}
	}

	protected void recoverOffset(GameObject p1, GameObject p2, float p3)
	{
		UnityEngine.Debug.Log("recovering " + p2.name);
		if (!ObjectRecoverOffset(p1, p2, p3))
		{
			lock (commands)
			{
				commands.Dequeue();
			}
		}
	}

	protected bool RotateObject(Quaternion p1, Vector3 p2, GameObject p3, float p4 = 0.125f)
	{
		if (null == p3)
		{
			return false;
		}
		float x = p1.eulerAngles.x + p2.x;
		float y = p1.eulerAngles.y + p2.y;
		float z = p1.eulerAngles.z + p2.z;
		Quaternion b = Quaternion.Euler(new Vector3(x, y, z));
		p3.transform.rotation = Quaternion.Lerp(p3.transform.rotation, b, p4 * Time.deltaTime);
		if (Quaternion.Angle(p3.transform.rotation, b) == 0f)
		{
			return false;
		}
		return true;
	}

	protected bool ObjectLookAtObject(GameObject p1, GameObject p2, float p3 = 0.125f)
	{
		if (null == p1 || null == p2)
		{
			UnityEngine.Debug.Log("exception - item null");
			return false;
		}
		Quaternion b = Quaternion.LookRotation(p1.transform.position - p2.transform.localPosition);
		p2.transform.rotation = Quaternion.Lerp(p2.transform.rotation, b, p3 * Time.deltaTime);
		if (Quaternion.Angle(p2.transform.rotation, b) == 0f)
		{
			return false;
		}
		return true;
	}

	protected bool ObjectRecoverOffset(GameObject p1, GameObject p2, float p3 = 0.125f)
	{
		if (null == p2)
		{
			UnityEngine.Debug.Log("exception - item null");
			return false;
		}
		Quaternion localRotation = Camera.main.transform.localRotation;
		Quaternion b = new Quaternion(0f - localRotation.x, 0f - localRotation.y, 0f - localRotation.z, localRotation.w);
		p1.transform.localRotation = Quaternion.Lerp(p1.transform.localRotation, b, p3 * Time.deltaTime);
		if (Quaternion.Angle(p1.transform.localRotation, b) == 0f)
		{
			return false;
		}
		return true;
	}
}
