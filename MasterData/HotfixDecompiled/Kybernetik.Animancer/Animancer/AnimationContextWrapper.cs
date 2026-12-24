namespace Animancer
{
	internal class AnimationContextWrapper : IAnimationContext
	{
		private StreamContext _streamContext;

		public TransformStreamHandle RootHandle
		{
			get
			{
				return _streamContext.RootHandle;
			}
			set
			{
				_streamContext.RootHandle = value;
			}
		}

		public NativeArray<TransformStreamHandle> Handles
		{
			get
			{
				return _streamContext.Handles;
			}
			set
			{
				_streamContext.Handles = value;
			}
		}

		public string[] HandleNames
		{
			get
			{
				return _streamContext.HandleNames;
			}
			set
			{
				_streamContext.HandleNames = value;
			}
		}

		public uint[] HandleHashCodes
		{
			get
			{
				return _streamContext.HandleHashCodes;
			}
			set
			{
				_streamContext.HandleHashCodes = value;
			}
		}

		public NativeArray<PropertyStreamHandle> CurveHandles
		{
			get
			{
				return _streamContext.CurveHandles;
			}
			set
			{
				_streamContext.CurveHandles = value;
			}
		}

		public string[] CurveHandleNames
		{
			get
			{
				return _streamContext.CurveHandleNames;
			}
			set
			{
				_streamContext.CurveHandleNames = value;
			}
		}

		public uint[] CurveHandleHashCodes
		{
			get
			{
				return _streamContext.CurveHandleHashCodes;
			}
			set
			{
				_streamContext.CurveHandleHashCodes = value;
			}
		}

		public AnimationContextWrapper()
		{
			_streamContext = new StreamContext();
		}

		public StreamContext GetStreamContext()
		{
			return _streamContext;
		}

		public void Dispose()
		{
			if (_streamContext != null)
			{
				_streamContext.Dispose();
				_streamContext = null;
			}
		}
	}
}
