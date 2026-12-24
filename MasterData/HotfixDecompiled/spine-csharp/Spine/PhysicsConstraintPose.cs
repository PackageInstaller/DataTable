namespace Spine
{
	public class PhysicsConstraintPose : IPose<PhysicsConstraintPose>
	{
		internal float inertia;

		internal float strength;

		internal float damping;

		internal float massInverse;

		internal float wind;

		internal float gravity;

		internal float mix;

		public float Inertia
		{
			get
			{
				return inertia;
			}
			set
			{
				inertia = value;
			}
		}

		public float Strength
		{
			get
			{
				return strength;
			}
			set
			{
				strength = value;
			}
		}

		public float Damping
		{
			get
			{
				return damping;
			}
			set
			{
				damping = value;
			}
		}

		public float MassInverse
		{
			get
			{
				return massInverse;
			}
			set
			{
				massInverse = value;
			}
		}

		public float Wind
		{
			get
			{
				return wind;
			}
			set
			{
				wind = value;
			}
		}

		public float Gravity
		{
			get
			{
				return gravity;
			}
			set
			{
				gravity = value;
			}
		}

		public float Mix
		{
			get
			{
				return mix;
			}
			set
			{
				mix = value;
			}
		}

		public void Set(PhysicsConstraintPose pose)
		{
			inertia = pose.inertia;
			strength = pose.strength;
			damping = pose.damping;
			massInverse = pose.massInverse;
			wind = pose.wind;
			gravity = pose.gravity;
			mix = pose.mix;
		}
	}
}
