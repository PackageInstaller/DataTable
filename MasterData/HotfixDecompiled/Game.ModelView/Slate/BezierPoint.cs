namespace Slate
{
	[Serializable]
	public class BezierPoint
	{
		public enum HandleStyle
		{
			Connected,
			Broken
		}

		[SerializeField]
		[ReadOnly]
		private BezierPath _path;

		[SerializeField]
		public Vector3 _position;

		[SerializeField]
		private Vector3 _handle1;

		[SerializeField]
		private Vector3 _handle2;

		[SerializeField]
		private HandleStyle _handleStyle;

		public HandleStyle handleStyle
		{
			get
			{
				return _handleStyle;
			}
			set
			{
				_handleStyle = value;
			}
		}

		public BezierPath path
		{
			get
			{
				return _path;
			}
			set
			{
				_path = value;
			}
		}

		public Vector3 position
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(((BezierPoint)(this)).path)).transform)).TransformPoint((_position));
			}
			set
			{
				_position = ((Transform)(((UnityEngine.Component)(((BezierPoint)(this)).path)).transform)).InverseTransformPoint((value));
			}
		}

		public Vector3 handle1LocalPosition
		{
			get
			{
				return _handle1;
			}
			private set
			{
								goto __obf_state_356_default;
				__obf_state_356_3:
					_handle2 = -(value);
					goto IL_0031;
				__obf_state_356_2:
					_handle1 = value;
					if (((BezierPoint)(this)).handleStyle == HandleStyle.Connected)
					{
						goto __obf_state_356_3;
					}
					goto IL_0031;
				__obf_state_356_0:
					((BezierPath)(((BezierPoint)(this)).path)).SetDirty();
					return;
				__obf_state_356_default:
					{
						if ((_handle1) != (value))
						{
							goto __obf_state_356_2;
						}
						return;
					}
				IL_0031:
					goto __obf_state_356_0;


			}
		}

		public Vector3 handle2LocalPosition
		{
			get
			{
				return _handle2;
			}
			private set
			{
								goto __obf_state_357_default;
				__obf_state_357_3:
					((BezierPath)(((BezierPoint)(this)).path)).SetDirty();
					return;
				__obf_state_357_1:
					_handle2 = value;
					if (((BezierPoint)(this)).handleStyle == HandleStyle.Connected)
					{
						goto __obf_state_357_0;
					}
					goto IL_008b;
				__obf_state_357_0:
					_handle1 = -(value);
					goto IL_008b;
				__obf_state_357_default:
					{
						if ((_handle2) != (value))
						{
							goto __obf_state_357_1;
						}
						return;
					}
				IL_008b:
					goto __obf_state_357_3;


			}
		}

		public Vector3 handle1Position
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(((BezierPoint)(this)).path)).transform)).TransformPoint(((_position) + (((BezierPoint)(this)).handle1LocalPosition)));
			}
			set
			{
				((BezierPoint)(this)).handle1LocalPosition = ((((Transform)(((UnityEngine.Component)(((BezierPoint)(this)).path)).transform)).InverseTransformPoint((value))) - (_position));
			}
		}

		public Vector3 handle2Position
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(((BezierPoint)(this)).path)).transform)).TransformPoint(((_position) + (((BezierPoint)(this)).handle2LocalPosition)));
			}
			set
			{
				((BezierPoint)(this)).handle2LocalPosition = ((((Transform)(((UnityEngine.Component)(((BezierPoint)(this)).path)).transform)).InverseTransformPoint((value))) - (_position));
			}
		}

		public BezierPoint(BezierPath path, Vector3 position)
		{
			((BezierPoint)(this)).path = (BezierPath)(path);
			((BezierPoint)(this)).position = (position);
		}
	}
}
