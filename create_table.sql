
CREATE TABLE IF NOT EXISTS recipes (
    id BIGSERIAL PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    description TEXT NOT NULL,
    steps INTEGER NOT NULL CHECK (steps > 0)
);

CREATE INDEX IF NOT EXISTS idx_recipes_title ON recipes(title);

