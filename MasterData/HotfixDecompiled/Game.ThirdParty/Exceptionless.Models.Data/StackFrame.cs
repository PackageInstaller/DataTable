namespace Exceptionless.Models.Data
{
	public class StackFrame : Method
	{
		public string FileName { get; set; }

		public int LineNumber { get; set; }

		public int Column { get; set; }

		protected bool Equals(StackFrame other)
		{
			if (Equals((Method)other))
			{
				return string.Equals(FileName, other.FileName);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((StackFrame)obj);
		}

		public override int GetHashCode()
		{
			return (base.GetHashCode() * 397) ^ ((FileName != null) ? FileName.GetHashCode() : 0);
		}
	}
}
