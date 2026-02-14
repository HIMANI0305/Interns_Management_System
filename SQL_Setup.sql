-- =====================================================
-- PostgreSQL Database Setup Script for Intern Management
-- =====================================================

-- Create the topic table first (since interns reference it)
CREATE TABLE IF NOT EXISTS public.t_topic (
    "TopicId" SERIAL PRIMARY KEY,
    "TopicName" VARCHAR(255) NOT NULL
);

-- Create the interns demo table
CREATE TABLE IF NOT EXISTS public.t_internsdemo (
    "InternId" SERIAL PRIMARY KEY,
    "InternName" VARCHAR(255),
    "Gender" VARCHAR(50),
    "TopicId" INTEGER,
    "Date_Of_Presentation" DATE,
    "Status" BOOLEAN DEFAULT false,
    "Topic_Image" VARCHAR(500),
    FOREIGN KEY ("TopicId") REFERENCES public.t_topic("TopicId")
);

-- Insert sample topics (optional - for testing)
INSERT INTO public.t_topic ("TopicName") VALUES 
    ('Web Development'),
    ('Data Science'),
    ('Machine Learning'),
    ('Mobile Development'),
    ('Cloud Computing')
ON CONFLICT DO NOTHING;

-- Insert sample interns (optional - for testing)
INSERT INTO public.t_internsdemo ("InternName", "Gender", "TopicId", "Date_Of_Presentation", "Status", "Topic_Image")
VALUES 
    ('John Doe', 'Male', 1, '2024-01-15', true, '/images/sample1.jpg'),
    ('Jane Smith', 'Female', 2, '2024-01-20', false, '/images/sample2.jpg'),
    ('Mike Johnson', 'Male', 3, '2024-02-01', true, NULL)
ON CONFLICT DO NOTHING;

-- Verify the data
SELECT * FROM public.t_topic;
SELECT * FROM public.t_internsdemo;
