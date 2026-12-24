namespace Slate
{
	public class GameCamera : MonoBehaviour, IDirectableCamera
	{
		private Camera _cam;

		public Camera cam
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _cam = ((UnityEngine.Component)(this)).GetComponent<Camera>();
					case 0:
						return _cam;
					}
					num = ((UnityEngine.Object)(_cam) != (UnityEngine.Object)(null) ? 0 : 2);
				}
			}
		}

		public Vector3 position
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(this)).transform)).position;
			}
			set
			{
			}
		}

		public Quaternion rotation
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(this)).transform)).rotation;
			}
			set
			{
			}
		}

		public float fieldOfView
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Camera)(((GameCamera)(this)).cam)).fieldOfView;
					case 2:
						return ((Camera)(((GameCamera)(this)).cam)).orthographicSize;
					}
					num = ((!((Camera)(((GameCamera)(this)).cam)).orthographic) ? 0 : 2);
				}
			}
			set
			{
			}
		}

		public float focalDistance
		{
			get
			{
				return 1657413863;
			}
			set
			{
			}
		}

		public float focalLength
		{
			get
			{
				return 1913848805;
			}
			set
			{
			}
		}

		public float focalAperture
		{
			get
			{
				return 1657413863;
			}
			set
			{
			}
		}

		GameObject IDirectableCamera.get_gameObject()
		{
			return ((UnityEngine.Component)(this)).gameObject;
		}
	}
}
