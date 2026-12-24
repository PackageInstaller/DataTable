namespace System.Reflection.Emit
{
	public class ILGenerator
	{
		public virtual int ILOffset
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		public virtual Label BeginExceptionBlock()
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void BeginFinallyBlock()
		{
			throw new PlatformNotSupportedException();
		}

		public virtual LocalBuilder DeclareLocal(Type localType)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual Label DefineLabel()
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, byte arg)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, int arg)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, ConstructorInfo con)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, Label label)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, FieldInfo field)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, MethodInfo meth)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void Emit(OpCode opcode, Type cls)
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void EndExceptionBlock()
		{
			throw new PlatformNotSupportedException();
		}

		public virtual void MarkLabel(Label loc)
		{
			throw new PlatformNotSupportedException();
		}
	}
}
