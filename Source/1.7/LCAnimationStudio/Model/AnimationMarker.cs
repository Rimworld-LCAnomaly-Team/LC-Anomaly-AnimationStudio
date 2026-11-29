namespace LCAnimationStudio.Model
{
    public sealed class AnimationMarker
    {
        public int Tick;
        public AnimationMarkerType Type;
        public string Label;

        public AnimationMarker Clone()
        {
            return (AnimationMarker)MemberwiseClone();
        }
    }
}
