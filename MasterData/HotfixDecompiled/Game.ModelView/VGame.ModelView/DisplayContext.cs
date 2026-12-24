namespace VGame.ModelView
{
	public class DisplayContext
	{
		public const int NoPlayingCamera = int.MinValue;

		private Dictionary<System.Type, object> _extras;

		public Dictionary<int, DisplaySlotContext> Slots { get; } = new Dictionary<int, DisplaySlotContext>();

		public Dictionary<int, DisplayCameraContext> Cameras { get; } = new Dictionary<int, DisplayCameraContext>();

		public List<int> FocusSlotIndices { get; } = new List<int>();

		public int PlayingCameraIndex { get; private set; } = -2147483648;

		public List<int> PlayingCameraSlots { get; } = new List<int>();

		public bool HasPlayingCamera => ((((DisplayContext)(this)).PlayingCameraIndex == -2147483648) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		public void SetPlayingCamera(int cameraIndex, List<int> slotIndices)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((DisplayContext)(this)).PlayingCameraSlots.AddRange(slotIndices);
					return;
				}
				((DisplayContext)(this)).PlayingCameraIndex = (cameraIndex);
				((DisplayContext)(this)).PlayingCameraSlots.Clear();
				if (slotIndices != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void ClearPlayingCamera()
		{
			((DisplayContext)(this)).PlayingCameraIndex = (-2147483648);
			((DisplayContext)(this)).PlayingCameraSlots.Clear();
		}

		public DisplaySlotContext AddSlotContext(DisplaySlotContext slot)
		{
			((DisplayContext)(this)).Slots[((DisplaySlotContext)(slot)).SlotIndex] = slot;
			return slot;
		}

		public DisplayCameraContext AddCameraContext(DisplayCameraContext camera)
		{
			((DisplayContext)(this)).Cameras[((DisplayCameraContext)(camera)).CameraIndex] = camera;
			return camera;
		}

		public DisplaySlotContext GetSlotContext(int slotIndex)
		{
			return ((DisplayContext)(this)).Slots.GetValueOrDefault(slotIndex);
		}

		public bool GetSlotContext(int slotIndex, out DisplaySlotContext context)
		{
			context = ((DisplayContext)(this)).Slots.GetValueOrDefault(slotIndex);
			return context != null;
		}

		public DisplayCameraContext GetCameraContext(int cameraIndex)
		{
			return ((DisplayContext)(this)).Cameras.GetValueOrDefault(cameraIndex);
		}

		public void SetFocusSlots(IEnumerable<int> indices)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((DisplayContext)(this)).FocusSlotIndices.AddRange(indices);
					return;
				}
				((DisplayContext)(this)).FocusSlotIndices.Clear();
				if (indices != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetExtra<T>(T value) where T : class
		{
			if (_extras == null)
			{
				_extras = new Dictionary<System.Type, object>();
			}
			_extras[typeof(T)] = value;
		}

		public T GetExtra<T>() where T : class
		{
			if (_extras == null || !_extras.TryGetValue(typeof(T), out var value))
			{
				return null;
			}
			return value as T;
		}
	}
}
