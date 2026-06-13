        // Create function to, given a vector and a target vector, calculate the axis and angle of rotation needed to align to the target vector
        void getAxisAndAngle(Vector3D vectorToAim, Vector3D vectorTarget, out Vector3D axis, out double angle)
        {
            // First normalize both vectors
            vectorToAim.Normalize();
            vectorTarget.Normalize();

            // Get the axis between the two using cross product
            axis = Vector3D.Normalize(Vector3D.Cross(vectorTarget, vectorToAim));

            // Get the angle of rotation needed
            double dot = Vector3D.Dot(vectorToAim, vectorTarget);
            dot = MathHelper.Clamp(dot, -1, 1);
            angle = Math.Acos(dot);
        }